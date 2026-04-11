using System;
using System.Collections.Generic;
using System.Linq;

namespace Quasar.AbilitiesService
{
    /// <summary>
    /// The main service responsible for building and managing all abilities available in the game.
    /// It takes raw configuration data and uses various factories to construct fully operational ability instances.
    /// </summary>
    public class AbilitiesHandler : IAbilitiesHandler
    {
        private List<IAbility> abilities;
        private readonly IEnumerable<AbilityDataSO> abilitiesDataSO;
        private readonly IFactory<IEffect> effectFactory;
        private readonly IFactory<IProjectileFactory> projectileFactory;
        private readonly IAbilityFactory abilityFactory;
        
        /// <summary>
        /// Initializes a new instance of the <see cref="AbilitiesHandler"/> class.
        /// </summary>
        /// <param name="abilitiesDataSO">A collection of plain data objects containing the configuration for each ability.</param>
        /// <param name="effectFactory">A factory for creating effect instances by key.</param>
        /// <param name="projectileFactory">A factory for creating projectile factory instances by key.</param>
        /// <param name="abilityFactory">A factory, implemented by the game, for creating concrete ability instances.</param>
        public AbilitiesHandler(IEnumerable<AbilityDataSO> abilitiesDataSO, IFactory<IEffect> effectFactory,
            IFactory<IProjectileFactory> projectileFactory, IAbilityFactory abilityFactory)
        {
            this.abilitiesDataSO = abilitiesDataSO;
            this.effectFactory = effectFactory;
            this.projectileFactory = projectileFactory;
            this.abilityFactory = abilityFactory;
            BuildAbilities();
        }
        
        /// <inheritdoc />
        public IAbility GetAbilityByName(string abilityName)
        {
            var ability = abilities.FirstOrDefault(a => a.AbilityData.Name == abilityName);
            return ability;
        }

        /// <inheritdoc />
        public List<IAbility> GetAbilities(List<string> abilityNames)
        {
            // This method is not yet implemented.
            throw new System.NotImplementedException();
        }

        private void BuildAbilities()
        {
            abilities = new List<IAbility>();
            
            foreach(var abilitySO in abilitiesDataSO)
            {
                var effects = new List<IEffect>();
                foreach (var effectName in abilitySO.effects)
                {
                    effects.Add(effectFactory.CreateByKey(effectName));
                }
                
                var abilityData = new AbilityData()
                {
                    Name = abilitySO.abilityName,
                    Description = abilitySO.description,
                    ProjectileFactory = projectileFactory.CreateByKey(abilitySO.projectileFactory),
                    Effects = effects.ToArray()
                };
                
                abilities.Add(abilityFactory.CreateAbility(abilityData));
            }
        }
    }
}
