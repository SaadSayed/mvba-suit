using System;

namespace SuitSystem.Core.Common.Persistence.Validation.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ValidationIsNotPrimaryKeyForThisRequestAttribute : Attribute
    {
    }
}