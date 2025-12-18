using System;
using System.Runtime.CompilerServices;

namespace Eniject
{
    public static class DependencyContextExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IRegistrationConfigurator Register<T>(this DependencyContext context, Lifetime lifetime) where T : class
        {
            return context.Register(typeof(T), lifetime);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IRegistrationConfigurator Register<TDependency, TKey>(this DependencyContext context, Lifetime lifetime, TKey key) where TDependency : class
        {
            return context.Register(typeof(TDependency), lifetime, key);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IRegistrationConfigurator Register(this DependencyContext context, Type type, Lifetime lifetime)
        {
            return context.Register(new RegistrationBuilder(type, lifetime, uint.MinValue));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IRegistrationConfigurator Register<TKey>(this DependencyContext context, Type type, Lifetime lifetime, TKey key)
        {
            return context.Register(new RegistrationBuilder(type, lifetime, key.FNV1a32()));
        }
    }
}