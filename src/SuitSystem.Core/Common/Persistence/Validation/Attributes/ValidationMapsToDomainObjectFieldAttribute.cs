using System;

using JetBrains.Annotations;

namespace SuitSystem.Core.Common.Persistence.Validation.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ValidationMapsToDomainObjectFieldAttribute : Attribute
    {
        public ValidationMapsToDomainObjectFieldAttribute([NotNull] string domainObjectFieldName, bool ignoreShouldHaveTsNotNullCheck=false, bool ignoreNamedConstantValueCheck = false)
        {
            DomainObjectFieldName = domainObjectFieldName;
            IgnoreShouldHaveTsNotNullCheck = ignoreShouldHaveTsNotNullCheck;
            IgnoreNamedConstantValueCheck = ignoreNamedConstantValueCheck;
        }
        [NotNull]
        public string DomainObjectFieldName { get; }
        public bool IgnoreShouldHaveTsNotNullCheck { get; }
        public bool IgnoreNamedConstantValueCheck { get; }
    }
}