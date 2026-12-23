namespace GlitchGarden
{
    /// <summary>One thorn on its way down a lane.</summary>
    public readonly struct Shot
    {
        /// <summary>Cells a second.</summary>
        private const float Pace = 7f;

        public readonly int Lane;
        /// <summary>In cells from home.</summary>
        public readonly float At;

        public Shot(int lane, float at)
        {
            Lane = lane;
            At = at;
        }

        public Shot Moved(float dt) => new Shot(Lane, At + Pace * dt);
    }
}
