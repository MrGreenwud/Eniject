using System;

namespace Eniject
{
    public interface IFactory<out T>
    {
        public T Create(Type type, IDependencyResolver resolver);
    }
}