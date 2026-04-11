using UnityEngine;

namespace Quasar.AbilitiesService
{
    /// <summary>
    /// Defines the contract for a factory that creates projectile instances.
    /// </summary>
    public interface IProjectileFactory
    {
        /// <summary>
        /// Instantiates and returns a projectile prefab.
        /// </summary>
        /// <param name="user">The Transform of the entity firing the projectile, used as the spawn point.</param>
        /// <returns>A new instance of a <see cref="ProjectileBase"/>.</returns>
        public ProjectileBase InstantiateProjectile(Transform user);
    }
}
