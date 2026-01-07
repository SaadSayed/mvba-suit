using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    public interface IHavePopulateLegalAssistantFieldsReact 
    {
        [CanBeNull, ValidationType(typeof(Office), FieldValidationType.DomainTypeKey)]
        string OfficeKey { get; }
        [CanBeNull]
        RequestPhoneModel Phone { get; }
        [CanBeNull, ValidationRequireNonEmpty]
        string SignatureName { get; }
        [NotNull, ValidationRequireNonEmpty]
        string Name { get; }
    }
}