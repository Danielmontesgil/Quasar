namespace Quasar.AbilitiesService
{
    /// <summary>
    /// Defines the contract for a factory responsible for creating concrete ability instances.
    /// This interface is intended to be implemented by the final game project to provide specific ability implementations.
    /// </summary>
    public interface IAbilityFactory
    {
        /// <summary>
        /// Creates a concrete ability instance based on its runtime data.
        /// </summary>
        /// <param name="data">The fully resolved runtime data for the ability to be created.</param>
        /// <returns>A new instance of a class implementing <see cref="IAbility"/>.</returns>
        public IAbility CreateAbility(AbilityData data);
    }
}
