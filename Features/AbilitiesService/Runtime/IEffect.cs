namespace Quasar.AbilitiesService
{
    /// <summary>
    /// Represents an effect that can be applied to a target.
    /// </summary>
    public interface IEffect
    {
        /// <summary>
        /// Applies the logic of the effect to a specified target.
        /// </summary>
        /// <param name="target">The target entity to receive the effect.</param>
        public void ApplyEffect(ITargetable target);
    }
}
