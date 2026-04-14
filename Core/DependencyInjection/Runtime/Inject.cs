using System;

namespace Quasar.DependencyInjection
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = true)]
    public sealed class Inject : Attribute
    {
    }
}