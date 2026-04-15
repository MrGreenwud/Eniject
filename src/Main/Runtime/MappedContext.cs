using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Assertions;

namespace Eniject
{
    public class MappedContext : IDependencyResolver
    {
        private readonly IReadOnlyDictionary<DependencyKey, Registration> _registrations;
        private readonly Dictionary<DependencyKey, object> _singletonInstances = new();

        public MappedContext(
            IReadOnlyDictionary<DependencyKey, Registration> registrations,
            Dictionary<DependencyKey, object> singletonInstances)
        {
            _registrations = registrations;
            _singletonInstances = singletonInstances;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public object Resolve(Type type, uint key)
        {
            TryResolve(type, key, out object result);
            Assert.IsNotNull(result, $"Dependency of type '{type}' with key '{key}' not found");
            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryResolve(Type type, uint key, out object result)
        {
            Assert.IsFalse(type.IsGenericType || !type.ContainsGenericParameters,
                $"Type {type} must not be an open generic type or contain unbound generic parameters.");

            DependencyKey dependencyKey = DependencyKey.Create(type, key);

            if (!_registrations.TryGetValue(dependencyKey, out Registration registration))
            {
                if (!_registrations.TryGetValue(DependencyKey.Create(type.GetGenericTypeDefinition(), key), out registration))
                {
                    result = null;
                    return false;
                }
            }

            if (registration.Lifetime == Lifetime.Singleton)
            {
                if (!_singletonInstances.TryGetValue(dependencyKey, out result))
                {
                    Assert.IsNotNull(registration.Factory, $"The registration for '{type.Name}' is missing a factory for Singleton resolution.");
                    result = registration.Factory.Create(type, this);
                    _singletonInstances.Add(dependencyKey, result);
                }
            }
            else
            {
                Assert.IsNotNull(registration.Factory, $"The registration for '{type.Name}' is missing a factory for Transient resolution.");
                result = registration.Factory.Create(type, this);
            }

            return true;
        }

        public void Dispose()
        {
            foreach (object instance in _singletonInstances.Values)
                (instance as IDisposable)?.Dispose();
        }
    }
}