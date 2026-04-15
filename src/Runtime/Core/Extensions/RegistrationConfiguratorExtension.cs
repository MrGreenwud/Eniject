using System;
using System.Runtime.CompilerServices;

namespace Eniject
{
    public static class RegistrationConfiguratorExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IRegistrationConfigurator As<T>(this IRegistrationConfigurator configurator)
        {
            return configurator.As(typeof(T));
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IRegistrationConfigurator As(this IRegistrationConfigurator configurator, params Type[] types)
        {
            foreach (Type type in types)
                configurator.As(type);

            return configurator;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void FromFactory<T>(this IRegistrationConfigurator configurator, Func<Type, IDependencyResolver, T> factory) where T : class
        {
            configurator.FromFactory(new DelegateFactory<T>(factory));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void FromFactory<T>(this IRegistrationConfigurator configurator, Func<IDependencyResolver, T> factory) where T : class
        {
            configurator.FromFactory(new DelegateFactory<T>((type, resolver) => factory(resolver)));
        }
    }
}