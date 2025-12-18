namespace Eniject
{
    public interface IDependencyRegister
    {
        public IRegistrationConfigurator Register(RegistrationBuilder builder);
    }
}