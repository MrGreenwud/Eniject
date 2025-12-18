using System;

namespace Eniject
{
    public interface IRegistrationConfigurator
    {
        public IRegistrationConfigurator FromInstance(object instance);
        public IRegistrationConfigurator FromFactory<T>(IFactory<T> factory) where T : class;
        public IRegistrationConfigurator AsSelf();
        public IRegistrationConfigurator As(Type type);
    }
}