using System;
using UnityEngine;

namespace Quasar.AbilitiesService
{
    /// <summary>
    /// An abstract base class for all projectile behaviors in the ability system.
    /// Concrete projectiles should inherit from this class.
    /// </summary>
    public abstract class ProjectileBase : MonoBehaviour
    {
        [SerializeField]
        protected float speed;

        /// <summary>
        /// Fired when the projectile collides with a valid target.
        /// Provides the <see cref="ITargetable"/> component of the collided object.
        /// </summary>
        public abstract event EventHandler<ITargetable> onCollision;

        /// <summary>
        /// Defines the movement logic for the projectile. This should be called every frame.
        /// </summary>
        /// <param name="deltaTime">The time elapsed since the last frame, typically Time.deltaTime.</param>
        public abstract void Move(float deltaTime);
    }
}
