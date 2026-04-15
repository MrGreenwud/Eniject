using System;

namespace Eniject
{
    public class DelegateFactory<T> : IFactory<T>
    {
        private readonly Func<Type, IDependencyResolver, T> _factory;

        public DelegateFactory(Func<Type, IDependencyResolver, T> factory)
        {
            _factory = factory;
        }

        public T Create(Type type, IDependencyResolver resolver) => _factory(type, resolver);
    }
}