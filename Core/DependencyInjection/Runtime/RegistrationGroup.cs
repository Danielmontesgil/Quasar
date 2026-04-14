using System.Collections.Generic;

namespace Quasar.DependencyInjection
{
    internal class RegistrationGroup
    {
        public Registration Default { get; set; }
        public Dictionary<string, Registration> Keyed { get; } = new();
    }
}