using UnityEngine;

namespace Quasar.AbilitiesService
{
    /// <summary>
    /// Represents a single ability that can be used by an entity.
    /// </summary>
    public interface IAbility
    {
        /// <summary>
        /// Gets or sets the runtime data associated with this ability instance,
        /// including its resolved effects and factories.
        /// </summary>
        public AbilityData AbilityData { get; set; }
            
        /// <summary>
        /// Executes the logic of the ability.
        /// </summary>
        /// <param name="user">The Transform of the entity using the ability, used to determine position and orientation.</param>
        public void Use(Transform user);
    }
}
