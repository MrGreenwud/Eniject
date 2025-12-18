using System;
using System.Runtime.CompilerServices;

namespace Eniject
{
    public static class FnvHash32Extensions
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint FNV1a32(this char value, uint offset = 2166136261u, uint prime = 16777619u)
        {
            return Mix(value, offset, prime);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint FNV1a32(this short value, uint offset = 2166136261u, uint prime = 16777619u)
        {
            return Mix((uint)value, offset, prime);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint FNV1a32(this ushort value, uint offset = 2166136261u, uint prime = 16777619u)
        {
            return Mix(value, offset, prime);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint FNV1a32(this int value, uint offset = 2166136261u, uint prime = 16777619u)
        {
            return Mix((uint)value, offset, prime);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint FNV1a32(this uint value, uint offset = 2166136261u, uint prime = 16777619u)
        {
            return Mix(value, offset, prime);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint FNV1a32(this long value, uint offset = 2166136261u, uint prime = 16777619u)
        {
            uint hash = Mix((uint)value, offset, prime);
            return Mix((uint)(value >> 32), hash, prime);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint FNV1a32(this ulong value, uint offset = 2166136261u, uint prime = 16777619u)
        {
            uint hash = Mix((uint)value, offset, prime);
            return Mix((uint)(value >> 32), hash, prime);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint FNV1a32(this float value, uint offset = 2166136261u, uint prime = 16777619u)
        {
            int bits = BitConverter.SingleToInt32Bits(value);
            return bits.FNV1a32(offset, prime);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint FNV1a32(this double value, uint offset = 2166136261u, uint prime = 16777619u)
        {
            long bits = BitConverter.DoubleToInt64Bits(value);
            return bits.FNV1a32(offset, prime);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint FNV1a32(this decimal value, uint offset = 2166136261u, uint prime = 16777619u)
        {
            var bits = decimal.GetBits(value);
            uint hash = offset;
            hash = hash.FNV1a32((uint)bits[0], prime);
            hash = hash.FNV1a32((uint)bits[1], prime);
            hash = hash.FNV1a32((uint)bits[2], prime);
            hash = hash.FNV1a32((uint)bits[3], prime);
            return hash;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint FNV1a32(this Enum value, uint offset = 2166136261u, uint prime = 16777619u)
        {
            return value.GetHashCode().FNV1a32(offset, prime);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint FNV1a32(this string value, uint offset = 2166136261u, uint prime = 16777619u)
        {
            if (value == null)
                return offset;

            uint hash = offset;

            for (int i = 0; i < value.Length; i++)
                hash = hash.FNV1a32(value[i], prime);

            return hash;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint FNV1a32(this object value, uint offset = 2166136261u, uint prime = 16777619u)
        {
            return value.GetHashCode().FNV1a32(offset, prime);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint Mix(uint value, uint offset = 2166136261u, uint prime = 16777619u)
        {
            uint hash = offset;
            hash ^= (uint)value;
            hash *= prime;
            return hash;
        }
    }
}