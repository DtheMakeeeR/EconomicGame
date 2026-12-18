using System;
using UnityEngine;

namespace YavNav
{
    // Flat-top axial coordinates. Q points down-right, R points down.
    [Serializable]
    public struct HexCoordinates : IEquatable<HexCoordinates>
    {
        [SerializeField] int q;
        [SerializeField] int r;
        public int Q => q;
        public int R => r;

        public HexCoordinates(int q, int r)
        {
            this.q = q;
            this.r = r;
        }

        public int DistanceTo(HexCoordinates other)
        {
            int dq = q - other.q;
            int dr = r - other.r;
            return (Math.Abs(dq) + Math.Abs(dr) + Math.Abs(dq + dr)) / 2;
        }

        public bool Equals(HexCoordinates other) => q == other.q && r == other.r;
        public override bool Equals(object obj) => obj is HexCoordinates other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(q, r);
        public override string ToString() => $"({q}, {r})";
    }
}
