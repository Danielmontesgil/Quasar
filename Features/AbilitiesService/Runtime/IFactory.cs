namespace Quasar.AbilitiesService
{
    /// <summary>
    /// Defines a generic factory for creating objects of type <typeparamref name="T"/> using a string key.
    /// This is used as an abstraction layer between the business logic and the DI container's automatic factory feature.
    /// </summary>
    /// <typeparam name="T">The base type of the objects to create.</typeparam>
    public interface IFactory<T>
    {
        /// <summary>
        /// Creates an instance of a type that implements <typeparamref name="T"/> based on a registration key.
        /// </summary>
        /// <param name="key">The key used to identify the concrete type to create.</param>
        /// <returns>A new or cached instance of the requested type.</returns>
        public T CreateByKey(string key);
    }
}
