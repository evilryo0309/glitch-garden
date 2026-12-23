using System;
using System.Collections.Generic;

namespace GlitchGarden
{
    /// <summary>In the order the levels bring them in.</summary>
    public enum PlantKind { Sundial, Thorn, Stone, Chime }

    /// <summary>What all plants of one kind share.</summary>
    public sealed class PlantType
    {
        public const int SundialMinutes = 5, ChimeHits = 3;

        private static readonly IReadOnlyDictionary<PlantKind, PlantType> All = new Dictionary<PlantKind, PlantType>
        {
            [PlantKind.Sundial] = new PlantType(price: 15, health: 4, every: 8f),
            [PlantKind.Thorn] = new PlantType(price: 25, health: 5, every: 1.2f),
            [PlantKind.Stone] = new PlantType(price: 20, health: 30, every: float.PositiveInfinity),
            [PlantKind.Chime] = new PlantType(price: 40, health: 6, every: 2.5f),
        };

        public static readonly IReadOnlyList<PlantKind> Kinds = (PlantKind[])Enum.GetValues(typeof(PlantKind));

        /// <summary>In minutes, the money of the garden.</summary>
        public readonly int Price;
        /// <summary>Bites it takes.</summary>
        public readonly int Health;
        /// <summary>Seconds from one shot, ring or pay to the next.</summary>
        public readonly float Every;

        private PlantType(int price, int health, float every)
        {
            Price = price;
            Health = health;
            Every = every;
        }

        public static PlantType Of(PlantKind kind) => All[kind];
    }

    public sealed class Plant
    {
        /// <summary>How far a chime rings along its lanes, in cells.</summary>
        public const float ChimeReach = 2f;

        public readonly PlantKind Kind;
        public readonly int Lane, Cell;

        /// <summary>The middle of its cell, in cells from home.</summary>
        public float At => Cell + 0.5f;
        public int Health { get; internal set; }
        /// <summary>Seconds since it last fired, rang or paid.</summary>
        public float SinceWork { get; internal set; }
        public float Age { get; internal set; }
        public float SinceBitten { get; internal set; } = 9f;

        public PlantType Type => PlantType.Of(Kind);

        internal Plant(PlantKind kind, int lane, int cell)
        {
            Kind = kind;
            Lane = lane;
            Cell = cell;
            Health = Type.Health;
        }

        internal bool Reaches(Glitch glitch) => Math.Abs(glitch.Lane - Lane) <= 1 && Math.Abs(glitch.At - At) <= ChimeReach;
    }
}
