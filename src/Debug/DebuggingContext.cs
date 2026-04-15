using System;
using System.Runtime.CompilerServices;
using UnityEngine.Assertions;

namespace Eniject
{
#if DEBUG
    public class DebuggingContext : IDependencyResolver.Wrapper
    {
        private readonly ResolveTrace _resolveTrace = new();

        public DebuggingContext(IDependencyResolver dependencyResolver)
            : base(dependencyResolver) { }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override object Resolve(Type type, uint key)
        {
            Assert.IsTrue(_resolveTrace.Enter(type, key), $"Cyclic dependency detected when resolving type '{type.Name}' with key '{key}'.\nTrace:\n{_resolveTrace}");

            try
            {
                return base.Resolve(type, key);
            }
            finally
            {
                _resolveTrace.Exit();
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override bool TryResolve(Type type, uint key, out object result)
        {
            Assert.IsTrue(_resolveTrace.Enter(type, key), $"Cyclic dependency detected when resolving type '{type.Name}' with key '{key}'.\nTrace:\n{_resolveTrace}");

            try
            {
                return base.TryResolve(type, key, out result);
            }
            finally
            {
                _resolveTrace.Exit();
            }
        }
    }
#endif
}