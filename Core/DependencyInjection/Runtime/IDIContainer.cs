using System;

namespace Quasar.DependencyInjection
{
    /// <summary>
    /// Provides an interface for a lightweight Inversion of Control (IoC) container
    /// that manages dependency resolution and object lifetimes.
    /// </summary>
    public interface IDIContainer
    {
        /// <summary>
        /// Registers a type mapping with a singleton lifetime. A single instance of the implementation
        /// will be created on first resolution and reused for all subsequent requests.
        /// </summary>
        /// <typeparam name="TInterface">The interface or base type to register.</typeparam>
        /// <typeparam name="TImplementation">The concrete type that implements the interface.</typeparam>
        /// <param name="key">An optional key to register a specific named implementation.</param>
        void RegisterSingleton<TInterface, TImplementation>(string key = "");

        /// <summary>
        /// Registers a type mapping with a transient lifetime. A new instance of the implementation
        /// will be created every time the type is resolved.
        /// </summary>
        /// <typeparam name="TInterface">The interface or base type to register.</typeparam>
        /// <typeparam name="TImplementation">The concrete type that implements the interface.</typeparam>
        /// <param name="key">An optional key to register a specific named implementation.</param>
        void RegisterTransient<TInterface, TImplementation>(string key = "");

        /// <summary>
        /// Registers an existing object instance. This instance will be treated as a singleton
        /// and will be returned for all requests for its type.
        /// </summary>
        /// <typeparam name="TInstance">The type of the instance being registered.</typeparam>
        /// <param name="instance">The existing object instance to register.</param>
        /// <param name="key">An optional key to register a specific named instance.</param>
        void RegisterInstance<TInstance>(TInstance instance, string key = "");

        /// <summary>
        /// Registers an existing object instance against a specific type known at runtime.
        /// This is useful when the exact type is not known at compile time, such as when iterating
        /// through a collection of objects from reflection.
        /// </summary>
        /// <param name="instance">The existing object instance to register.</param>
        /// <param name="registrationType">The type to register the instance against.</param>
        /// <param name="key">An optional key to register a specific named instance.</param>
        /// <exception cref="ResolutionException">Thrown if the instance is not assignable to the registration type.</exception>
        void RegisterInstance(object instance, Type registrationType, string key = "");

        /// <summary>
        /// Registers a type mapping with a transient lifetime using a custom factory lambda.
        /// A new instance will be created by the factory every time the type is resolved.
        /// </summary>
        /// <typeparam name="TInterface">The interface or base type to register.</typeparam>
        /// <typeparam name="TImplementation">The concrete type that implements the interface.</typeparam>
        /// <param name="lambda">A factory function that takes the container and returns an instance.</param>
        /// <param name="key">An optional key to register a specific named implementation.</param>
        void RegisterFactoryTransient<TInterface, TImplementation>(Func<IDIContainer, TImplementation> lambda, string key = "");

        /// <summary>
        /// Registers a type mapping with a singleton lifetime using a custom factory lambda.
        /// A single instance will be created by the factory on first resolution and reused.
        /// </summary>
        /// <typeparam name="TInterface">The interface or base type to register.</typeparam>
        /// <typeparam name="TImplementation">The concrete type that implements the interface.</typeparam>
        /// <param name="lambda">A factory function that takes the container and returns an instance.</param>
        /// <param name="key">An optional key to register a specific named implementation.</param>
        void RegisterFactorySingleton<TInterface, TImplementation>(Func<IDIContainer, TImplementation> lambda, string key = "");

        /// <summary>
        /// Injects dependencies into the fields and properties of an existing object.
        /// The target object's type will be scanned for members decorated with the [Inject] attribute.
        /// </summary>
        /// <param name="target">The object instance to perform injection on.</param>
        void Inject(object target);

        /// <summary>
        /// Resolves a dependency for the specified type, constructing and injecting
        /// any required dependencies according to their registered lifetimes.
        /// </summary>
        /// <typeparam name="T">The type of the object to resolve.</typeparam>
        /// <returns>A fully constructed instance of the requested type.</returns>
        /// <exception cref="ResolutionException">Thrown if the type or its dependencies cannot be resolved.</exception>
        T Resolve<T>();
    }
}
