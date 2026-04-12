using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Quasar.DependencyInjection
{
    /// <summary>
    /// A lightweight, robust Inversion of Control (IoC) container that manages dependency
    /// resolution, object lifetimes, and automatic factory generation.
    /// </summary>
    public class DIContainer : IDIContainer
    {
        private readonly Dictionary<Type, RegistrationGroup> registeredTypes = new ();
        private readonly HashSet<Type> resolutionSet = new ();
        
        /// <inheritdoc />
        public void RegisterSingleton<TInterface, TImplementation>(string key = "")
        {
            RegisterInternal<TInterface, TImplementation>(key, LifeTime.Singleton);
        }

        /// <inheritdoc />
        public void RegisterTransient<TInterface, TImplementation>(string key = "")
        {
            RegisterInternal<TInterface, TImplementation>(key);
        }

        /// <inheritdoc />
        public void RegisterInstance<TInstance>(TInstance instance, string key = "")
        {
            RegisterInstanceInternal(instance, typeof(TInstance), key);
        }

        /// <inheritdoc />
        public void RegisterInstance(object instance, Type registrationType, string key = "")
        {
            if (!registrationType.IsAssignableFrom(instance.GetType()))
            {
                throw new ResolutionException(
                    $"You are trying to assign a instance of type {instance.GetType()} to an incompatible type {registrationType}.");
            }
            
            RegisterInstanceInternal(instance, registrationType, key);
        }

        /// <inheritdoc />
        public void RegisterFactoryTransient<TInterface, TImplementation>(Func<IDIContainer, TImplementation> lambda, string key = "")
        {
            RegisterFactoryInternal<TInterface, TImplementation>(lambda, LifeTime.Transient, key);
        }
        
        /// <inheritdoc />
        public void RegisterFactorySingleton<TInterface, TImplementation>(Func<IDIContainer, TImplementation> lambda, string key = "")
        {
            RegisterFactoryInternal<TInterface, TImplementation>(lambda, LifeTime.Singleton, key);
        }

        /// <inheritdoc />
        public T Resolve<T>()
        {
            return (T)Resolve(typeof(T));
        }

        private void RegisterInternal<TInterface, TImplementation>(string key = "", LifeTime lifeTime = LifeTime.Transient)
        {
            if (!registeredTypes.TryGetValue(typeof(TInterface), out var registrationGroup))
            {
                registrationGroup = new RegistrationGroup();
            }
            
            if (!string.IsNullOrEmpty(key))
            {
                registrationGroup.Keyed[key] = new Registration(typeof(TImplementation), lifeTime);
            }
            else
            {
                registrationGroup.Default = new Registration(typeof(TImplementation), lifeTime);
            }
            registeredTypes[typeof(TInterface)] = registrationGroup;
        }

        private void RegisterInstanceInternal(object instance, Type registrationType, string key = "")
        {
            if (!registeredTypes.TryGetValue(registrationType, out var registrationGroup))
            {
                registrationGroup = new RegistrationGroup();
            }
            
            if (!string.IsNullOrEmpty(key))
            {
                var registration = new Registration(registrationType, LifeTime.Singleton)
                {
                    Instance = instance
                };
                registrationGroup.Keyed[key] = registration;
            }
            else
            {
                // Instances are always treated as singletons
                registrationGroup.Default = new Registration(registrationType, LifeTime.Singleton)
                {
                    Instance = instance
                };
            }

            registeredTypes[registrationType] = registrationGroup;
        }

        private void RegisterFactoryInternal<TInterface, TImplementation>(Func<IDIContainer, TImplementation> lambda, LifeTime lifeTime, string key)
        {
            if (!registeredTypes.TryGetValue(typeof(TInterface), out var registrationGroup))
            {
                registrationGroup = new RegistrationGroup();
            }

            if (!string.IsNullOrEmpty(key))
            {
                var registration = new Registration(typeof(TImplementation), lifeTime, (c)=> lambda(c));
                registrationGroup.Keyed[key] = registration;
            }
            else
            {
                registrationGroup.Default = new Registration(typeof(TImplementation), lifeTime, (c)=> lambda(c));
            }
            
            registeredTypes[typeof(TInterface)] = registrationGroup;
        }

        private object Resolve(Type typeToResolve)
        {
            if (resolutionSet.Contains(typeToResolve))
            {
                throw new ResolutionException(
                    $"Circular dependency detected. {BuildResolutionChain()}");
            }

            resolutionSet.Add(typeToResolve);

            try
            {
                // Handle automatic factory generation
                if (typeToResolve.IsGenericType && typeToResolve.GetGenericTypeDefinition() == typeof(Func<,>))
                {
                    var genericArguments = typeToResolve.GetGenericArguments();
                    var returnType = genericArguments[1];
                    
                    var methodInfo = GetType().GetMethod(nameof(CreateFactory), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    var genericMethod = methodInfo?.MakeGenericMethod(returnType);

                    return genericMethod?.Invoke(this, null);
                }
                
                // Handle default resolution
                if (registeredTypes.TryGetValue(typeToResolve, out var registrationGroup))
                {
                    if (registrationGroup.Default != null)
                    {
                        return ConstructInstanceLifeTimeBased(registrationGroup.Default);
                    }
                }
                
                throw new ResolutionException(
                    $"The type {typeToResolve.Name} couldn't be resolved. It has not been registered. {BuildResolutionChain()}");
            }
            catch (Exception e) when (e is not ResolutionException) 
            {
                if (e is not TargetInvocationException)
                {
                    // Wrap any unexpected exception to provide more context.
                    throw new ResolutionException(
                        $"An error occurred while resolving type {typeToResolve.Name}. {BuildResolutionChain()}", e);
                }
                throw new ResolutionException(
                    $"An error occurred while resolving type {typeToResolve.Name}. {BuildResolutionChain()}", e.InnerException ?? e);
            }
            finally
            {
                resolutionSet.Remove(typeToResolve);
            }
        }

        private object ResolveKeyed(Type returnType, string key)
        {
            if (registeredTypes.TryGetValue(returnType, out var registrationGroup))
            {
                if (registrationGroup.Keyed.TryGetValue(key, out var registration))
                {
                    return ConstructInstanceLifeTimeBased(registration);
                }
            }
            
            throw new ResolutionException($"The key \"{key}\" hasn't been registered for the type {returnType.Name}.");
        }

        private static List<Type> GetConstructorParamsType(Type type)
        {
            // For simplicity, we assume there is only one public constructor.
            return type.GetConstructors()[0].GetParameters().Select(parameter => parameter.ParameterType).ToList();
        }

        private object ConstructInstanceLifeTimeBased(Registration registration)
        {
            if (registration.LifeTime == LifeTime.Transient)
            {
                return registration.Factory != null ? registration.Factory(this) : ConstructInstance(registration.ImplementationType);
            }

            // Singleton lifetime
            registration.Instance ??= registration.Factory != null ? registration.Factory(this) : ConstructInstance(registration.ImplementationType);

            return registration.Instance;
        }

        private object ConstructInstance(Type typeToConstruct)
        {
            var constructorTypes = GetConstructorParamsType(typeToConstruct);
            var instances = new object[constructorTypes.Count];

            for (var i = 0; i < instances.Length; i++)
            {
                instances[i] = Resolve(constructorTypes[i]);
            }
                    
            return Activator.CreateInstance(typeToConstruct, instances);
        }
        
        private Func<string, T> CreateFactory<T>()
        {
            return key => (T)ResolveKeyed(typeof(T), key);
        }

        private string BuildResolutionChain()
        {
            var stringBuilder = new StringBuilder("Resolution Chain: ");
            var count = 0;
            foreach(var type in resolutionSet)
            {
                stringBuilder.Append(type.Name);
                if (++count < resolutionSet.Count)
                {
                    stringBuilder.Append(" -> ");
                }
            }

            return stringBuilder.ToString();
        }
        
        private enum LifeTime
        {
            Singleton,
            Transient
        }

        private class Registration
        {
            public LifeTime LifeTime { get; }
            public Type ImplementationType { get; }
            public Func<IDIContainer, object> Factory { get; }
            public object Instance { get; set; }
            
            public Registration(Type implementationType, LifeTime lifeTime = LifeTime.Transient, Func<IDIContainer, object> factory = null)
            {
                LifeTime = lifeTime;
                ImplementationType = implementationType;
                Factory = factory;
            }
        }

        private class RegistrationGroup
        {
            public Registration Default { get; set; }
            public Dictionary<string, Registration> Keyed { get; } = new();
        }
    }
}
