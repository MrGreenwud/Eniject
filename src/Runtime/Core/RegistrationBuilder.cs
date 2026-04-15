using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Assertions;

namespace Eniject
{
    public sealed class RegistrationBuilder : IRegistrationConfigurator
    {
        public readonly Type ImplementationType;
        public readonly uint Key;

        private object _instance;
        private readonly List<Type> _interfaceTypes = new();
        private IFactory<object> _factory;
        private Lifetime _lifetime;

        public object Instance => _instance;
        public IReadOnlyList<Type> InterfaceTypes => _interfaceTypes.AsReadOnly();
        public IFactory<object> Factory => _factory;
        public Lifetime Lifetime => _lifetime;

        public RegistrationBuilder(Type implementationType, Lifetime lifetime, uint key)
        {
            ImplementationType = implementationType;
            _lifetime = lifetime;
            Key = key;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IRegistrationConfigurator FromInstance(object instance)
        {
            Assert.IsTrue(_lifetime == Lifetime.Singleton, "FromInstance can only be used with Singleton lifetime.");
            Assert.IsNull(_instance, "An instance has already been set for this registration.");
            Assert.IsTrue(ImplementationType.IsAssignableFrom(instance.GetType()), $"The provided instance type '{instance.GetType().Name}' is not assignable to '{ImplementationType.Name}'.");

            _instance = instance;
            return this;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IRegistrationConfigurator FromFactory<T>(IFactory<T> factory) where T : class
        {
            Assert.IsNull(_instance, "An instance has already been set for this registration and cannot be used together with a factory.");
            Assert.IsTrue(ImplementationType.IsAssignableFrom(typeof(T)), $"The factory's return type '{typeof(T).Name}' is not assignable to '{ImplementationType.Name}'.");

            _factory = factory;
            return this;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IRegistrationConfigurator AsSelf() => As(ImplementationType);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IRegistrationConfigurator As(Type type)
        {
            Assert.IsFalse(_interfaceTypes.Contains(type), $"The type '{type.Name}' has already been registered for this implementation.");
            Assert.IsTrue(ImplementationType.IsAssignableFrom(type), $"The specified service type '{type.Name}' is not assignable from '{ImplementationType.Name}'.");

            _interfaceTypes.Add(type);
            return this;
        }

        public Registration Build()
        {
            return new(_lifetime, _factory);
        }
    }
}