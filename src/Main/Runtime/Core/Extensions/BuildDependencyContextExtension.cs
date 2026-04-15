using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using NUnit.Framework;

namespace Eniject
{
    public static class BuildDependencyContextExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ScopedContext BuildMappedScope(this DependencyContext context, IDependencyResolver parent)
        {
            return context.BuildMappedScope(new Lazy<IDependencyResolver>(() => parent));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ScopedContext BuildMappedScope(this DependencyContext context, Lazy<IDependencyResolver> parent)
        {
            return new(context.BuildMapped(), parent);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IDependencyResolver BuildMapped(this DependencyContext context)
        {
            var maps = context.BuildDependencyMap();

#if DEBUG
            return new DebuggingContext(new MappedContext(maps.Item1, maps.Item2));
#else 
            return new MappedContext(maps.Item1, maps.Item2));
#endif
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static (IReadOnlyDictionary<DependencyKey, Registration>, Dictionary<DependencyKey, object>) BuildDependencyMap(this DependencyContext context)
        {
            Dictionary<DependencyKey, Registration> registrations = new(context.RegistrationBuilders.Count);
            Dictionary<DependencyKey, object> instances = new(context.RegistrationBuilders.Count);

            foreach (RegistrationBuilder builder in context.RegistrationBuilders)
            {
                if (builder.InterfaceTypes.Count > 0)
                {
                    foreach (Type interfaceType in builder.InterfaceTypes)
                        Add(interfaceType, builder.Key, builder);
                }
                else
                {
                    Add(builder.ImplementationType, builder.Key, builder);
                }
            }

            return (registrations, instances);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            void Add(Type type, uint key, RegistrationBuilder builder)
            {
                DependencyKey dependencyKey = DependencyKey.Create(type, key);

                registrations.Add(dependencyKey, builder.Build());

                if (builder.Lifetime == Lifetime.Singleton && builder.Factory == null)
                {
                    Assert.IsNotNull(builder.Instance, $"Registration with type: {type}, key: {key} was set as Singleton, but Instance was not set");
                    instances.Add(dependencyKey, builder.Instance);
                }
            }
        }
    }
}