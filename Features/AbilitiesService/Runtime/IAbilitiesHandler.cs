using System.Collections.Generic;

namespace Quasar.AbilitiesService
{
    /// <summary>
    /// Defines the contract for a service that manages the lifecycle and retrieval of abilities.
    /// </summary>
    public interface IAbilitiesHandler
    {
        /// <summary>
        /// Retrieves a fully constructed ability instance by its unique name.
        /// </summary>
        /// <param name="abilityName">The name of the ability to retrieve.</param>
        /// <returns>The requested <see cref="IAbility"/> instance, or null if not found.</returns>
        public IAbility GetAbilityByName(string abilityName);

        /// <summary>
        /// Retrieves a list of fully constructed ability instances based on a list of names.
        /// </summary>
        /// <param name="abilityNames">A list of names of the abilities to retrieve.</param>
        /// <returns>A list containing the requested <see cref="IAbility"/> instances.</returns>
        public List<IAbility> GetAbilities(List<string> abilityNames);
    }
}
