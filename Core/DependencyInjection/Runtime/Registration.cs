using System;

namespace Quasar.DependencyInjection
{
    internal class Registration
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
}