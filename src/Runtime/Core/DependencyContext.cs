using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Eniject
{
    public sealed class DependencyContext : IDependencyRegister
    {
        private readonly List<RegistrationBuilder> _registrationBuilders = new();

        public IReadOnlyList<RegistrationBuilder> RegistrationBuilders => _registrationBuilders;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IRegistrationConfigurator Register(RegistrationBuilder builder)
        {
            _registrationBuilders.Add(builder);
            return builder;
        }
    }
}