using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace Quasar.AbilitiesService.Tests
{
    // --- Mocks and Stubs for Testing ---

    public class MockEffect : IEffect
    {
        public string Name { get; set; }
        public void ApplyEffect(ITargetable target) { }
    }

    public class MockProjectileFactory : IProjectileFactory
    {
        public string Name { get; set; }
        public ProjectileBase InstantiateProjectile(UnityEngine.Transform user) => null;
    }

    public class MockAbility : IAbility
    {
        public AbilityData AbilityData { get; set; }
        public void Use(UnityEngine.Transform user) { }
    }

    public class MockEffectFactory : IFactory<IEffect>
    {
        public IEffect CreateByKey(string key)
        {
            // For testing, we just return a mock effect with the key as its name.
            return new MockEffect { Name = key };
        }
    }

    public class MockProjectileFactoryFactory : IFactory<IProjectileFactory>
    {
        public IProjectileFactory CreateByKey(string key)
        {
            // For testing, we return a mock factory with the key as its name.
            return new MockProjectileFactory { Name = key };
        }
    }

    public class MockAbilityFactory : IAbilityFactory
    {
        public IAbility CreateAbility(AbilityData data)
        {
            // For testing, we return a mock ability and assign the data.
            return new MockAbility { AbilityData = data };
        }
    }

    [TestFixture]
    public class AbilitiesHandlerTests
    {
        [Test]
        public void BuildAbilities_WithValidData_ConstructsAbilitiesCorrectly()
        {
            // ARRANGE
            
            // 1. Create fake configuration data (the DTOs)
            var abilityConfigs = new List<AbilityDataSO>
            {
                new AbilityDataSO
                {
                    abilityName = "TestFireball",
                    description = "A test fireball",
                    projectileFactory = "SimpleProjectile",
                    effects = new[] { "Burning", "ExtraDamage" }
                },
                new AbilityDataSO
                {
                    abilityName = "TestFrostbolt",
                    description = "A test frostbolt",
                    projectileFactory = "IceProjectile",
                    effects = new[] { "Freezing" }
                }
            };

            // 2. Create mock factories
            var mockEffectFactory = new MockEffectFactory();
            var mockProjectileFactoryFactory = new MockProjectileFactoryFactory();
            var mockAbilityFactory = new MockAbilityFactory();

            // 3. Create the handler to be tested, injecting the fake data and mock factories
            var handler = new AbilitiesHandler(
                abilityConfigs, 
                mockEffectFactory, 
                mockProjectileFactoryFactory, 
                mockAbilityFactory
            );

            // ACT
            // The BuildAbilities() method is called in the constructor, so no explicit Act step is needed.
            // We retrieve the result.
            var fireball = handler.GetAbilityByName("TestFireball");
            var frostbolt = handler.GetAbilityByName("TestFrostbolt");

            // ASSERT
            
            // Check Fireball
            Assert.IsNotNull(fireball);
            Assert.AreEqual("TestFireball", fireball.AbilityData.Name);
            Assert.AreEqual("SimpleProjectile", (fireball.AbilityData.ProjectileFactory as MockProjectileFactory)?.Name);
            Assert.AreEqual(2, fireball.AbilityData.Effects.Length);
            Assert.IsTrue(fireball.AbilityData.Effects.Any(e => (e as MockEffect)?.Name == "Burning"));
            Assert.IsTrue(fireball.AbilityData.Effects.Any(e => (e as MockEffect)?.Name == "ExtraDamage"));

            // Check Frostbolt
            Assert.IsNotNull(frostbolt);
            Assert.AreEqual("TestFrostbolt", frostbolt.AbilityData.Name);
            Assert.AreEqual("IceProjectile", (frostbolt.AbilityData.ProjectileFactory as MockProjectileFactory)?.Name);
            Assert.AreEqual(1, frostbolt.AbilityData.Effects.Length);
            Assert.IsTrue(frostbolt.AbilityData.Effects.Any(e => (e as MockEffect)?.Name == "Freezing"));
        }
    }
}
