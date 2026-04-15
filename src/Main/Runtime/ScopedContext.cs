using System;
using System.Runtime.CompilerServices;
using UnityEngine.Assertions;

namespace Eniject
{
    public class ScopedContext : IDependencyResolver.Wrapper
    {
        private readonly Lazy<IDependencyResolver> _parent;

        public ScopedContext(
            IDependencyResolver dependencyResolver,
            Lazy<IDependencyResolver> parent)
            : base(dependencyResolver)
        {
            _parent = parent;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override object Resolve(Type type, uint key)
        {
            if (!base.TryResolve(type, key, out object result))
            {
                Assert.IsNotNull(_parent.Value, $"Dependency of type '{type}' with key '{key}' not found");
                result = _parent.Value.Resolve(type, key);
            }

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override bool TryResolve(Type type, uint key, out object result)
        {
            if (!base.TryResolve(type, key, out result))
                _parent.Value.TryResolve(type, key, out result);

            return result != null;
        }
    }
}