using System;
using System.Linq;
using Kit;
using UnityEngine;

namespace GlitchGarden
{
    /// <summary>Connects the page, the fingers and the speaker to the rules, and the rules to a look.</summary>
    [RequireComponent(typeof(Camera), typeof(AudioListener))]
    public sealed class Game : MonoBehaviour
    {
        private const string BestKey = "best", MutedKey = "muted";
        private const float MusicVolume = 0.4f;

        [SerializeField] private Look look;
        [SerializeField] private Shader paint;

        private Stage stage;
        private Painter painter;
        private Speaker speaker;
        private readonly PauseControls pauseControls = new PauseControls();
        /// <summary>Width and height in screen pixels, and how many of them are one pixel of the page.</summary>
        private Vector3 screen;
        private Vector2 pointed;
        private bool probed;

        private static Vector3 ScreenNow => new Vector3(Screen.width, Screen.height, WebPage.PixelRatio);
        private Field FieldNow => Field.Fit(screen.x / screen.z, screen.y / screen.z);

        private View View
        {
            get
            {
                var field = stage.Session.Layout.Field;
                return View.Fit(screen.x, screen.y, field.Width, field.Height, screen.z);
            }
        }

        private void Awake()
        {
            screen = ScreenNow;
            var calm = WebPage.ReducedMotion;
            var words = WebPage.Query("lang") == "en" ? Words.En : Words.Zh;
            var seed = (uint)DateTime.Now.Ticks;
            var session = new Session(Levels.All, FieldNow, seed, PlayerPrefs.GetInt(BestKey), calm);
            stage = new Stage(session, words, calm) { Touch = WebPage.FingerFirst, Muted = PlayerPrefs.GetInt(MutedKey) == 1 };
            painter = new Painter(paint);
            speaker = new Speaker(gameObject) { Muted = stage.Muted };
            foreach (What what in Enum.GetValues(typeof(What))) speaker.Prepare(Sounds.For(what));
            speaker.Prepare(Sounds.Music, loop: true);
            probed = WebPage.Query("probe") != null;
            WebPage.SleepWhenHidden();
        }

        private void OnDestroy() => painter.Dispose();

        private void Update()
        {
            FollowScreen();
            if (WebPage.WasLeft() || PauseControls.Asked && !Pause.IsOn) stage.Session.Halt();
            else if (Pause.IsOn) ReadPause();
            else Play();
            speaker.Paused = Pause.IsOn;
            if (probed) WebPage.ShareState(Probe.Describe(stage, View));
        }

        private Pause Pause => stage.Session.Pause;

        private void ReadPause()
        {
            if (Input.GetKeyDown(KeyCode.M)) ToggleSound();
            var pointer = Pointer.Read();
            if (pointer.Began && ButtonAt(pointer) == CornerButton.Sound) ToggleSound();
            var choice = pauseControls.Read(Pause, PauseScreen.Lay(Pause, stage.Words.Pause, View), View);
            stage.PauseDown = pauseControls.Down;
            if (choice == null) return;
            stage.Advance(Time.unscaledDeltaTime, default, choice);
            SaveBest();
            PlaySounds();
        }

        private void Play()
        {
            var controls = ReadControls();
            stage.Advance(Time.unscaledDeltaTime, controls);
            if (controls.Pressed) speaker.PlayMusic(Sounds.Music, MusicVolume);
            PlaySounds();
        }

        private void OnPostRender() => painter.Paint(View, () => look.Draw(painter, stage));

        private void FollowScreen()
        {
            var now = ScreenNow;
            if (now == screen) return;
            screen = now;
            stage.Session.Resize(FieldNow);
        }

        private Controls ReadControls()
        {
            if (Input.GetKeyDown(KeyCode.M)) ToggleSound();
            var pointer = Pointer.Read();
            var moved = pointer.At != pointed;
            pointed = pointer.At;
            View.ToField(pointer.At.x, pointer.At.y, out var x, out var y);
            if (pointer.Began)
            {
                stage.Touch = pointer.Touch;
                var button = ButtonAt(pointer);
                if (button == null) return Began(pointer);
                if (button == CornerButton.Sound) ToggleSound();
                else stage.Session.Halt();
                return default;
            }
            if (Input.anyKeyDown) return ReadKeys();
            return moved && !pointer.Touch ? Controls.Over(x, y) : default;
        }

        // A quick finger is gone again by now, so this is where it landed and not where it is.
        private Controls Began(in Pointer pointer)
        {
            View.ToField(pointer.BeganAt.x, pointer.BeganAt.y, out var x, out var y);
            return Controls.Tap(x, y);
        }

        private CornerButton? ButtonAt(in Pointer pointer)
        {
            View.ToField(pointer.BeganAt.x, pointer.BeganAt.y, out var x, out var y);
            return Corner.At(View, x, y, stage.Session.CanPause);
        }

        private static Controls ReadKeys()
        {
            PlantKind? pick = null;
            for (var i = 0; i < PlantType.Kinds.Count; i++)
                if (Input.GetKeyDown(KeyCode.Alpha1 + i)) pick = PlantType.Kinds[i];
            return new Controls(pick, Way(KeyCode.LeftArrow, KeyCode.RightArrow), Way(KeyCode.UpArrow, KeyCode.DownArrow),
                Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return));
        }

        private static int Way(KeyCode less, KeyCode more) => (Input.GetKeyDown(more) ? 1 : 0) - (Input.GetKeyDown(less) ? 1 : 0);

        private void ToggleSound()
        {
            stage.Muted = speaker.Muted = !speaker.Muted;
            PlayerPrefs.SetInt(MutedKey, stage.Muted ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void PlaySounds()
        {
            // Several thorns in one frame are one sound.
            foreach (var what in stage.Session.Happenings.Select(happening => happening.What).Distinct())
            {
                speaker.Play(Sounds.For(what));
                if (what == What.LevelCleared || what == What.LevelLost) SaveBest();
            }
        }

        private void SaveBest()
        {
            PlayerPrefs.SetInt(BestKey, stage.Session.Score.Best);
            PlayerPrefs.Save();
        }
    }
}
