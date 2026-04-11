using System;
using UnityEngine;

namespace Quasar.AbilitiesService
{
    /// <summary>
    /// A runtime class that holds the fully resolved data and dependencies for a single ability instance.
    /// </summary>
    [Serializable]
    public class AbilityData
    {
        /// <summary>
        /// The unique name of the ability.
        /// </summary>
        public string Name;
        /// <summary>
        /// A user-facing description of what the ability does.
        /// </summary>
        public string Description;
        /// <summary>
        /// The icon used to represent the ability in the UI.
        /// </summary>
        public Texture2D Icon;
        /// <summary>
        /// The visual effect particle system to play when the ability is used.
        /// </summary>
        public ParticleSystem Vfx;
        /// <summary>
        /// The resolved factory responsible for creating this ability's projectiles.
        /// </summary>
        public IProjectileFactory ProjectileFactory;
        /// <summary>
        /// The array of resolved effects that this ability will apply upon impact or use.
        /// </summary>
        public IEffect[] Effects;
    }
    
    /// <summary>
    /// A plain data class (DTO) used for serializing ability configuration data, typically from a ScriptableObject.
    /// This class uses primitive types (strings) to avoid direct dependencies on assets.
    /// </summary>
    [Serializable]
    public class AbilityDataSO
    {
        /// <summary>
        /// The unique name of the ability.
        /// </summary>
        public string abilityName;
        /// <summary>
        /// A user-facing description of what the ability does.
        /// </summary>
        public string description;
        /// <summary>
        /// The resource path or key for the ability's UI icon.
        /// </summary>
        public string icon;
        /// <summary>
        /// The resource path or key for the ability's visual effect.
        /// </summary>
        public string vfx;
        /// <summary>
        /// The registration key for the projectile factory to be used.
        /// </summary>
        public string projectileFactory;
        /// <summary>
        /// An array of registration keys for the effects to be applied.
        /// </summary>
        public string[] effects;
    }
}
