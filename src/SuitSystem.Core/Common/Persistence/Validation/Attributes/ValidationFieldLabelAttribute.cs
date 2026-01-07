using System;

using JetBrains.Annotations;

namespace SuitSystem.Core.Common.Persistence.Validation.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ValidationFieldLabelAttribute : Attribute
    {
        public ValidationFieldLabelAttribute([NotNull] string label)
        {
            Label = label;
        }

        [NotNull]
        public string Label { get; }
    }
}