using System;

using JetBrains.Annotations;

namespace SuitSystem.Core.Common.Persistence.Validation.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ValidationFieldRequiredMessageAttribute : Attribute
    {
        public ValidationFieldRequiredMessageAttribute([NotNull] string message)
        {
            Message = message;
        }

        [NotNull]
        public string Message { get; }
    }
}