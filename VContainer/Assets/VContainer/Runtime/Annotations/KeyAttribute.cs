using System;

namespace VContainer
{
    // Not a PreserveAttribute: from managed stripping level Medium up, the linker removes those from parameters,
    // and the container then silently ignores the key.
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false, Inherited = true)]
    public class KeyAttribute : Attribute
    {
        public object Key { get; }

        public KeyAttribute(object key = null)
        {
            Key = key;
        }
    }
}
