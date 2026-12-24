using System.Collections.Generic;
using Kit;

namespace GlitchGarden
{
    /// <summary>Every text on screen. After a change here, run tools/fonts.py so the fonts hold the new characters.</summary>
    public sealed class Words
    {
        public string Subtitle, Start, HowToTouch, HowToKeys;
        public string Level, Cleared, Lost, Won;
        public string Best, Record, TryAgain, PlayAgain;
        public IReadOnlyList<string> LevelNames, LevelNews;
        /// <summary>In the order of <see cref="PlantKind"/>.</summary>
        public IReadOnlyList<string> PlantNames;
        public PauseWords Pause;

        /// <summary>True when the words are Chinese and need the Chinese title font.</summary>
        public bool Chinese;

        public const string Name = "GLITCH GARDEN";
        public static readonly IReadOnlyList<string> NameLines = Name.Split(' ');

        public static readonly Words Zh = new Words
        {
            Chinese = true,
            Pause = PauseWords.Zh,
            Subtitle = "2018 年只做到選單，2026 年做完",
            Start = "按一下開始",
            HowToTouch = "先點植物，再點格子",
            HowToKeys = "點植物再點格子，或用 1-4、方向鍵、空白鍵",
            Level = "第 {0} 關",
            LevelNames = new[] { "播種", "石頭", "鐘聲", "整點" },
            LevelNews = new[] { "每秒賺一分鐘，日晷賺更多", "石頭擋路，擋得最久", "鐘聲打到隔壁的路，小心會跳的", "全部一起來" },
            PlantNames = new[] { "日晷", "尖刺", "石頭", "響鐘" },
            Cleared = "過關",
            Lost = "燈全滅了",
            Won = "花園守住了",
            Best = "最高分",
            Record = "新紀錄",
            TryAgain = "再試一次",
            PlayAgain = "再玩一次",
        };

        public static readonly Words En = new Words
        {
            Pause = PauseWords.En,
            Subtitle = "Only menus in 2018, a game in 2026",
            Start = "Press to start",
            HowToTouch = "Tap a plant, then tap a cell",
            HowToKeys = "Click a plant, then a cell. Or keys: 1-4, arrows, space",
            Level = "LEVEL {0}",
            LevelNames = new[] { "Sowing", "Stones", "Chimes", "On the hour" },
            LevelNews = new[] { "A second earns a minute, a sundial earns more", "A stone holds a lane the longest", "Chimes ring into the next lanes. Skips jump", "All of them at once" },
            PlantNames = new[] { "Sundial", "Thorn", "Stone", "Chime" },
            Cleared = "CLEARED",
            Lost = "LIGHTS OUT",
            Won = "GARDEN SAVED",
            Best = "Best",
            Record = "New best",
            TryAgain = "Try again",
            PlayAgain = "Play again",
        };
    }
}
