namespace GlitchGarden
{
    /// <summary>What the player asks for in one frame, by finger, mouse or keys.</summary>
    public readonly struct Controls
    {
        /// <summary>Where the pointer is on the field, when it moved or pressed.</summary>
        public readonly (float X, float Y)? Pointer;
        public readonly bool Tapped;
        public readonly PlantKind? Pick;
        /// <summary>One step of the arrow keys, each -1, 0 or 1.</summary>
        public readonly int Right, Down;
        public readonly bool Plant;

        /// <summary>True when the frame holds a press that can start a game.</summary>
        public bool Pressed => Tapped || Plant;

        private Controls((float, float) pointer, bool tapped) : this() => (Pointer, Tapped) = (pointer, tapped);

        public Controls(PlantKind? pick = null, int right = 0, int down = 0, bool plant = false) : this()
        {
            Pick = pick;
            Right = right;
            Down = down;
            Plant = plant;
        }

        public static Controls Tap(float x, float y) => new Controls((x, y), true);

        public static Controls Over(float x, float y) => new Controls((x, y), false);
    }
}
