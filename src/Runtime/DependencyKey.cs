using System;
using System.Runtime.CompilerServices;

namespace Eniject
{
    public readonly struct DependencyKey : IEquatable<DependencyKey>
    {
        private readonly ulong _id;

        public DependencyKey(ulong id)
        {
            _id = id;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DependencyKey Create(Type type, uint key)
        {
            uint typeHash = RuntimeHelpers.GetHashCode(type).FNV1a32();
            return new(((ulong)typeHash << 32) | key);
        }

        public bool Equals(DependencyKey other) => other._id == _id;
        public override int GetHashCode() => _id.GetHashCode();
    }
}