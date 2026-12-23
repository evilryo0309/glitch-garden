namespace GlitchGarden
{
    public enum What
    {
        Picked,
        Planted,
        Refused,
        MinutesMade,
        ThornFired,
        ChimeRang,
        GlitchHit,
        GlitchDown,
        GlitchJumped,
        PlantBitten,
        PlantDown,
        LightOut,
        LevelStarted,
        LevelCleared,
        LevelLost,
    }

    /// <summary>One thing that happened in the garden, for the sounds and the effects to answer.</summary>
    public readonly struct Happening
    {
        public readonly What What;
        public readonly int Lane;
        /// <summary>In cells from home.</summary>
        public readonly float At;
        public readonly int Points;

        public Happening(What what, int lane = 0, float at = 0f, int points = 0)
        {
            What = what;
            Lane = lane;
            At = at;
            Points = points;
        }
    }
}
