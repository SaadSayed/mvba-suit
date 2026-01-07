using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    public interface IHavePopulateAttorneyFieldsReact 
    {
        [NotNull]
        string BarNumber { get; }
        [CanBeNull]
        string EFileTexasGuid { get; }
        [CanBeNull, ValidationType(FieldValidationType.Email), ValidationReplaceEmptyStringWithNull]
        string EFileTexasServiceContactEmail { get; }
        [CanBeNull]
        string EFileTexasServiceContactGuid { get; }
        [NotNull, ValidationType(FieldValidationType.Email), ValidationRequireNonEmpty]
        string Email { get; }
        [NotNull, ValidationRequireNonEmpty]
        string FirstName { get; }
        [CanBeNull, ValidationType(typeof(Gender)), ValidationReplaceEmptyStringWithNull]
        string GenderKey { get; }
        [NotNull, ValidationRequireNonEmpty]
        string Initials { get; }
        bool IsLitigationAttorney { get; }
        [NotNull, ValidationRequireNonEmpty]
        string LastName { get; }
        [CanBeNull]
        string MiddleName { get; }
        [NotNull, ValidationType(typeof(Office), FieldValidationType.DomainTypeKey)]
        string OfficeKey { get; }
        [CanBeNull]
        RequestPhoneModel Phone { get; }
        [CanBeNull, ValidationType(FieldValidationType.Email), ValidationReplaceEmptyStringWithNull]
        string SignatureEmail { get; }
        [CanBeNull]
        string SignatureFontLetter { get; }
        [NotNull, ValidationRequireNonEmpty]
        string SignatureName { get; }
    }
}