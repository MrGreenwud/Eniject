using System;
using System.Runtime.CompilerServices;

namespace Eniject
{
    public interface IDependencyResolver : IDisposable
    {
        public class Wrapper : IDependencyResolver
        {
            private readonly IDependencyResolver _resolver;

            public Wrapper(IDependencyResolver dependencyResolver)
            {
                _resolver = dependencyResolver;
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public virtual object Resolve(Type type, uint key) => _resolver.Resolve(type, key);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public virtual bool TryResolve(Type type, uint key, out object result) => _resolver.TryResolve(type, key, out result);

            public virtual void Dispose() => _resolver.Dispose();
        }

        public object Resolve(Type type, uint key);
        public bool TryResolve(Type type, uint key, out object result);
    }
}