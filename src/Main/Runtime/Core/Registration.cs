namespace Eniject
{
    public sealed class Registration
    {
        public readonly Lifetime Lifetime;
        public readonly IFactory<object> Factory;

        public Registration(Lifetime lifetime, IFactory<object> factory)
        {
            Lifetime = lifetime;
            Factory = factory;
        }
    }
}