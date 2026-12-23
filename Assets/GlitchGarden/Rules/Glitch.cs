using System;
using System.Collections.Generic;

namespace GlitchGarden
{
    /// <summary>In the order the levels bring them in.</summary>
    public enum GlitchKind { Blip, Bulk, Skip }

    /// <summary>What all glitches of one kind share.</summary>
    public sealed class GlitchType
    {
        private static readonly IReadOnlyDictionary<GlitchKind, GlitchType> All = new Dictionary<GlitchKind, GlitchType>
        {
            [GlitchKind.Blip] = new GlitchType(health: 5, bite: 1, pace: 0.36f, points: 100),
            [GlitchKind.Bulk] = new GlitchType(health: 16, bite: 3, pace: 0.24f, points: 300),
            [GlitchKind.Skip] = new GlitchType(health: 6, bite: 1, pace: 0.5f, points: 150),
        };

        public static readonly IReadOnlyList<GlitchKind> Kinds = (GlitchKind[])Enum.GetValues(typeof(GlitchKind));

        /// <summary>Hits it takes, and hits its bite takes from a plant.</summary>
        public readonly int Health, Bite;
        /// <summary>Cells a second.</summary>
        public readonly float Pace;
        public readonly int Points;

        private GlitchType(int health, int bite, float pace, int points)
        {
            Health = health;
            Bite = bite;
            Pace = pace;
            Points = points;
        }

        public static GlitchType Of(GlitchKind kind) => All[kind];
    }

    public sealed class Glitch
    {
        /// <summary>Where every glitch sets out: one cell beyond the last one.</summary>
        public const float Start = Garden.Cells + 1f;
        public const float Radius = 0.3f;
        internal const float BiteEvery = 1f, JumpPace = 2f, LandsBehind = 0.5f;
        private const float JumpLength = Garden.BiteFrom + LandsBehind;

        public readonly GlitchKind Kind;
        public readonly int Lane;

        /// <summary>In cells from home.</summary>
        public float At { get; internal set; } = Start;
        public int Health { get; internal set; }
        public float SinceHit { get; internal set; } = 9f;
        /// <summary>Seconds since the last bite at the plant in front of it. 0 while it walks.</summary>
        public float SinceBite { get; internal set; }
        /// <summary>Where the jump it is in will end, or null on the ground.</summary>
        public float? JumpTo { get; internal set; }

        /// <summary>How far the jump it is in has come, from 0 to 1. 0 on the ground.</summary>
        public float Jump => JumpTo is float landing ? 1f - (At - landing) / JumpLength : 0f;

        internal bool CanJump;

        public GlitchType Type => GlitchType.Of(Kind);

        internal Glitch(GlitchKind kind, int lane)
        {
            Kind = kind;
            Lane = lane;
            Health = Type.Health;
            CanJump = kind == GlitchKind.Skip;
        }
    }
}
