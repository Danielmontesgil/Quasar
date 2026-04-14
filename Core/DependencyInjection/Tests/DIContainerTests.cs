using NUnit.Framework;
using System;
using Quasar.DependencyInjection;

namespace Projects.AbilitySystem.Tests
{
    // --- Test Subjects (Dummy classes for testing) ---
    public interface IServiceA { }
    public class ServiceA : IServiceA { }

    public interface IServiceB { IServiceA ServiceA { get; } }
    public class ServiceB : IServiceB
    {
        public IServiceA ServiceA { get; }
        public ServiceB(IServiceA serviceA) { ServiceA = serviceA; }
    }

    public interface IKeyedService { }
    public class KeyedService1 : IKeyedService { }
    public class KeyedService2 : IKeyedService { }

    // For circular dependency test
    public interface ICircularA { }
    public class CircularA : ICircularA
    {
        public CircularA(ICircularB b) { }
    }
    public interface ICircularB { }
    public class CircularB : ICircularB
    {
        public CircularB(ICircularA a) { }
    }

    // For constructor exception test
    public interface IServiceWithFaultyConstructor { }
    public class ServiceWithFaultyConstructor : IServiceWithFaultyConstructor
    {
        public ServiceWithFaultyConstructor()
        {
            throw new InvalidOperationException("Constructor failed!");
        }
    }

    public class ServiceWithInjectedMembers
    {
        [Inject] public IServiceA FieldA;
        [Inject] private IServiceA _privateFieldA;
        [Inject] public IServiceA PropertyA { get; set; }
        public IServiceA PrivateFieldA => _privateFieldA;
    }

    public class DerivedServiceWithInjectedMembers : ServiceWithInjectedMembers
    {
        [Inject] public IServiceB PropertyB { get; set; }
    }

    public class CircularInjectA
    {
        [Inject] public CircularInjectB B;
    }
    public class CircularInjectB
    {
        public CircularInjectB(CircularInjectA a) { }
    }

    [TestFixture]
    public class DIContainerTests
    {
        private DIContainer container;

        [SetUp]
        public void SetUp()
        {
            container = new DIContainer();
        }

        [Test]
        public void Inject_FillsFieldsAndProperties()
        {
            // Arrange
            container.RegisterSingleton<IServiceA, ServiceA>();
            var target = new ServiceWithInjectedMembers();

            // Act
            container.Inject(target);

            // Assert
            Assert.IsNotNull(target.FieldA);
            Assert.IsNotNull(target.PropertyA);
            Assert.IsNotNull(target.PrivateFieldA);
            Assert.IsInstanceOf<ServiceA>(target.FieldA);
        }

        [Test]
        public void Inject_WorksWithInheritance()
        {
            // Arrange
            container.RegisterSingleton<IServiceA, ServiceA>();
            container.RegisterSingleton<IServiceB, ServiceB>();
            var target = new DerivedServiceWithInjectedMembers();

            // Act
            container.Inject(target);

            // Assert
            Assert.IsNotNull(target.FieldA);
            Assert.IsNotNull(target.PropertyB);
            Assert.IsInstanceOf<ServiceA>(target.FieldA);
            Assert.IsInstanceOf<ServiceB>(target.PropertyB);
        }

        [Test]
        public void Inject_CircularDependency_ThrowsResolutionException()
        {
            // Arrange
            container.RegisterTransient<CircularInjectA, CircularInjectA>();
            container.RegisterTransient<CircularInjectB, CircularInjectB>();
            var target = new CircularInjectA();

            // Act & Assert
            var ex = Assert.Throws<ResolutionException>(() => container.Inject(target));
            StringAssert.Contains("Circular dependency detected", ex.Message);
        }

        [Test]
        public void Resolve_MultipleThreads_WorksCorrectly()
        {
            // Arrange
            container.RegisterSingleton<IServiceA, ServiceA>();
            container.RegisterTransient<IServiceB, ServiceB>();

            // Act & Assert
            Assert.DoesNotThrow(() =>
            {
                System.Threading.Tasks.Parallel.For(0, 100, i =>
                {
                    var instance = container.Resolve<IServiceB>();
                    Assert.IsNotNull(instance);
                    Assert.IsNotNull(instance.ServiceA);
                });
            });
        }

        [Test]
        public void Resolve_Transient_ReturnsNewInstanceEveryTime()
        {
            // Arrange
            container.RegisterTransient<IServiceA, ServiceA>();

            // Act
            var instance1 = container.Resolve<IServiceA>();
            var instance2 = container.Resolve<IServiceA>();

            // Assert
            Assert.IsNotNull(instance1);
            Assert.IsNotNull(instance2);
            Assert.AreNotSame(instance1, instance2);
        }

        [Test]
        public void Resolve_Singleton_ReturnsSameInstanceEveryTime()
        {
            // Arrange
            container.RegisterSingleton<IServiceA, ServiceA>();

            // Act
            var instance1 = container.Resolve<IServiceA>();
            var instance2 = container.Resolve<IServiceA>();

            // Assert
            Assert.IsNotNull(instance1);
            Assert.AreSame(instance1, instance2);
        }

        [Test]
        public void Resolve_WithDependencies_ResolvesFullChain()
        {
            // Arrange
            container.RegisterTransient<IServiceA, ServiceA>();
            container.RegisterTransient<IServiceB, ServiceB>();

            // Act
            var instanceB = container.Resolve<IServiceB>();

            // Assert
            Assert.IsNotNull(instanceB);
            Assert.IsNotNull(instanceB.ServiceA);
            Assert.IsInstanceOf<ServiceA>(instanceB.ServiceA);
        }

        [Test]
        public void Resolve_RegisteredInstance_ReturnsTheExactInstance()
        {
            // Arrange
            var instance = new ServiceA();
            container.RegisterInstance<IServiceA>(instance);

            // Act
            var resolvedInstance = container.Resolve<IServiceA>();

            // Assert
            Assert.IsNotNull(resolvedInstance);
            Assert.AreSame(instance, resolvedInstance);
        }

        [Test]
        public void RegisterInstance_WithRuntimeType_ResolvesCorrectInstance()
        {
            // Arrange
            var instance = new ServiceA();
            container.RegisterInstance(instance, typeof(IServiceA));

            // Act
            var resolvedInstance = container.Resolve<IServiceA>();

            // Assert
            Assert.IsNotNull(resolvedInstance);
            Assert.AreSame(instance, resolvedInstance);
        }

        [Test]
        public void RegisterInstance_WithIncompatibleRuntimeType_ThrowsResolutionException()
        {
            // Arrange
            var instance = new ServiceA();

            // Act & Assert
            var ex = Assert.Throws<ResolutionException>(() => container.RegisterInstance(instance, typeof(IServiceB)));
            StringAssert.Contains("incompatible type", ex.Message);
        }

        [Test]
        public void RegisterInstance_WithConcreteRuntimeType_ResolvesCorrectly()
        {
            // Arrange
            var instance = new ServiceA();
            container.RegisterInstance(instance, typeof(ServiceA));

            // Act & Assert
            Assert.DoesNotThrow(() => container.Resolve<ServiceA>());
        }

        [Test]
        public void Resolve_CircularDependency_ThrowsResolutionException()
        {
            // Arrange
            container.RegisterTransient<ICircularA, CircularA>();
            container.RegisterTransient<ICircularB, CircularB>();

            // Act & Assert
            var ex = Assert.Throws<ResolutionException>(() => container.Resolve<ICircularA>());
            StringAssert.Contains("Circular dependency detected", ex.Message);
        }

        [Test]
        public void Resolve_AutomaticFactory_ResolvesKeyedServicesCorrectly()
        {
            // Arrange
            container.RegisterTransient<IKeyedService, KeyedService1>("Service1");
            container.RegisterTransient<IKeyedService, KeyedService2>("Service2");

            // Act
            var factory = container.Resolve<Func<string, IKeyedService>>();
            var instance1 = factory("Service1");
            var instance2 = factory("Service2");

            // Assert
            Assert.IsNotNull(factory);
            Assert.IsInstanceOf<KeyedService1>(instance1);
            Assert.IsInstanceOf<KeyedService2>(instance2);
        }

        [Test]
        public void Resolve_FactoryTransient_ReturnsNewInstanceEveryTime()
        {
            // Arrange
            int creationCount = 0;
            container.RegisterFactoryTransient<IServiceA, ServiceA>(c =>
            {
                creationCount++;
                return new ServiceA();
            });

            // Act
            var instance1 = container.Resolve<IServiceA>();
            var instance2 = container.Resolve<IServiceA>();

            // Assert
            Assert.IsNotNull(instance1);
            Assert.IsNotNull(instance2);
            Assert.AreNotSame(instance1, instance2);
            Assert.AreEqual(2, creationCount);
        }

        [Test]
        public void Resolve_FactorySingleton_ReturnsSameInstanceEveryTime()
        {
            // Arrange
            int creationCount = 0;
            container.RegisterFactorySingleton<IServiceA, ServiceA>(c =>
            {
                creationCount++;
                return new ServiceA();
            });

            // Act
            var instance1 = container.Resolve<IServiceA>();
            var instance2 = container.Resolve<IServiceA>();

            // Assert
            Assert.IsNotNull(instance1);
            Assert.AreSame(instance1, instance2);
            Assert.AreEqual(1, creationCount);
        }

        [Test]
        public void Resolve_FactoryWithKey_ResolvesCorrectly()
        {
            // Arrange
            container.RegisterFactoryTransient<IKeyedService, KeyedService1>(c => new KeyedService1(), "Key1");
            container.RegisterFactoryTransient<IKeyedService, KeyedService2>(c => new KeyedService2(), "Key2");

            // Act
            var factory = container.Resolve<Func<string, IKeyedService>>();
            var instance1 = factory("Key1");
            var instance2 = factory("Key2");

            // Assert
            Assert.IsInstanceOf<KeyedService1>(instance1);
            Assert.IsInstanceOf<KeyedService2>(instance2);
        }

        [Test]
        public void Resolve_UnregisteredType_ThrowsResolutionException()
        {
            // Act & Assert
            var ex = Assert.Throws<ResolutionException>(() => container.Resolve<IServiceA>());
            StringAssert.Contains("couldn't be resolved", ex.Message);
        }

        [Test]
        public void Resolve_UnregisteredKey_ThrowsResolutionException()
        {
            // Arrange
            container.RegisterTransient<IKeyedService, KeyedService1>("GoodKey");
            var factory = container.Resolve<Func<string, IKeyedService>>();

            // Act & Assert
            var ex = Assert.Throws<ResolutionException>(() => factory("BadKey"));
            StringAssert.Contains("hasn't been registered for the type", ex.Message);
        }

        [Test]
        public void Resolve_AutomaticFactory_WhenDependencyIsRegisteredAsKeyedInstance_ResolvesCorrectly()
        {
            // Arrange
            var instanceToRegister = new KeyedService1();
            container.RegisterInstance<IKeyedService>(instanceToRegister, "MyInstanceKey");

            // Act
            var factory = container.Resolve<Func<string, IKeyedService>>();
            var resolvedInstance = factory("MyInstanceKey");

            // Assert
            Assert.IsNotNull(resolvedInstance);
            Assert.AreSame(instanceToRegister, resolvedInstance, "The resolved instance should be the exact same object that was registered.");
        }

        // --- EDGE CASE TESTS ---

        [Test]
        public void Register_OverwritingRegistration_LastRegistrationWins()
        {
            // Arrange
            container.RegisterTransient<IServiceA, ServiceA>();
            container.RegisterSingleton<IServiceA, ServiceA>(); // Overwrite

            // Act
            var instance1 = container.Resolve<IServiceA>();
            var instance2 = container.Resolve<IServiceA>();

            // Assert
            Assert.AreSame(instance1, instance2, "Container should respect the last registration (Singleton).");
        }

        [Test]
        public void Resolve_TransientWithSingletonDependency_InjectsSameSingletonInstance()
        {
            // Arrange
            container.RegisterSingleton<IServiceA, ServiceA>();
            container.RegisterTransient<IServiceB, ServiceB>();

            // Act
            var instanceB1 = container.Resolve<IServiceB>();
            var instanceB2 = container.Resolve<IServiceB>();

            // Assert
            Assert.AreNotSame(instanceB1, instanceB2, "ServiceB should be transient.");
            Assert.AreSame(instanceB1.ServiceA, instanceB2.ServiceA, "The injected ServiceA should be the same singleton instance.");
        }

        [Test]
        public void Resolve_DependencyWithFaultyConstructor_ThrowsResolutionExceptionWithInnerException()
        {
            // Arrange
            container.RegisterTransient<IServiceWithFaultyConstructor, ServiceWithFaultyConstructor>();

            // Act & Assert
            var ex = Assert.Throws<ResolutionException>(() => container.Resolve<IServiceWithFaultyConstructor>());
            Assert.IsNotNull(ex.InnerException, "The original exception should be preserved as an inner exception.");
            Assert.IsInstanceOf<InvalidOperationException>(ex.InnerException, "The inner exception should be the one thrown from the constructor.");
        }

        [Test]
        public void Resolve_AutomaticFactory_ForSingletonKeyedService_ReturnsSameInstance()
        {
            // Arrange
            container.RegisterSingleton<IKeyedService, KeyedService1>("SingletonKey");
            var factory = container.Resolve<Func<string, IKeyedService>>();

            // Act
            var instance1 = factory("SingletonKey");
            var instance2 = factory("SingletonKey");

            // Assert
            Assert.IsNotNull(instance1);
            Assert.AreSame(instance1, instance2, "Factory should return the same instance for a keyed singleton.");
        }

        [Test]
        public void Resolve_ConcreteTypeNotRegistered_ThrowsResolutionException()
        {
            // Arrange
            // ServiceA is a concrete type, but it has not been registered.

            // Act & Assert
            var ex = Assert.Throws<ResolutionException>(() => container.Resolve<ServiceA>());
            StringAssert.Contains("couldn\'t be resolved", ex.Message);
        }
    }
}
