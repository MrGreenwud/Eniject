using System.Runtime.CompilerServices;

namespace Eniject
{
    public static class DependencyResolverExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TDependency Resolve<TDependency>(this IDependencyResolver resolver)
        {
            return (TDependency)resolver.Resolve(typeof(TDependency), 0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TDependency Resolve<TDependency, TKey>(this IDependencyResolver resolver, TKey key)
        {
            return (TDependency)resolver.Resolve(typeof(TDependency), key.FNV1a32());
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryResolve<TDependency>(this IDependencyResolver resolver, out TDependency result)
        {
            bool isResolved = resolver.TryResolve(typeof(TDependency), 0, out object result2);
            result = (TDependency)result2;
            return isResolved;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryResolve<TDependency, TKey>(this IDependencyResolver resolver, TKey key, out TDependency result)
        {
            bool isResolved = resolver.TryResolve(typeof(TDependency), key.FNV1a32(), out object result2);
            result = (TDependency)result2;
            return isResolved;
        }
    }
}