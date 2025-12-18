using System;
using System.Linq;
using System.Collections.Generic;

namespace Eniject
{
#if DEBUG
    public sealed class ResolveTrace
    {
        private readonly Stack<(Type, uint)> _trace = new();
        private readonly HashSet<(Type, uint)> _set = new();

        public IEnumerable<(Type, uint)> Path => _trace.Reverse();

        public bool Enter(Type type, uint key)
        {
            try
            {
                return _set.Add((type, key));
            }
            finally
            {
                _trace.Push((type, key));
            }
        }
        public void Exit()
        {
            var current = _trace.Pop();
            _set.Remove(current);
        }

        public void Break()
        {
            _trace.Clear();
            _set.Clear();
        }
    }
#endif
}