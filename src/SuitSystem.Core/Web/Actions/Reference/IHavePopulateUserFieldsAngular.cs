using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    public interface IHavePopulateUserFieldsAngular : IHaveUserPermissions
    {
        [CanBeNull, ValidationType(FieldValidationType.Email), ValidationReplaceEmptyStringWithNull]
        string EFileTexasEmail { get; }
        [NotNull, ValidationType(typeof(Office), FieldValidationType.DomainTypeKey)]
        DropDownListRequestModelHavingSelectedValueWithKey Office { get; }
        [CanBeNull, ValidationType(typeof(CourtesyTitleType))]
        DropDownListRequestModelHavingSelectedValueWithKey CourtesyTitle { get; }
        bool Active { get; }
        [NotNull]
        string FirstName { get; }
        [CanBeNull]
        string MiddleName { get; }
        [NotNull]
        string LastName { get; }
        [CanBeNull]
        string NameSuffix { get; }
        [CanBeNull]
        string Title { get; }
        [CanBeNull]
        string BarNumber { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string NotaryExpiration { get; }
        [CanBeNull]
        string SignatureName { get; }
        [CanBeNull]
        string SignatureFontLetter { get; }
        [CanBeNull]
        AngularPhoneModel Phone { get; }
        [CanBeNull]
        string PreferredName { get; }
        [CanBeNull]
        string Initials { get; }
        [CanBeNull, ValidationType(FieldValidationType.Email), ValidationReplaceEmptyStringWithNull]
        string Email { get; }
        [CanBeNull]
        string EFileTexasPassword { get; }
        bool IsLitigationLegalAssistant { get; }
        bool IsAdmin { get; }
        bool IsAttorney { get; }
        [CanBeNull, ValidationType(typeof(Gender))]
        DropDownListRequestModelHavingSelectedValueWithKey Gender { get; }
        [CanBeNull, ValidationType(FieldValidationType.Email), ValidationReplaceEmptyStringWithNull]
        string SignatureEmail { get; }
        [CanBeNull]
        string EFileTexasServiceContactGuid { get; }
        [CanBeNull]
        DropDownListRequestModelHavingSelectedValueWithKey EFileTexasGuid { get; }
        [CanBeNull, ValidationType(FieldValidationType.Email), ValidationReplaceEmptyStringWithNull]
        string EFileTexasServiceContactEmail { get; }
        bool IsSuitLegalAssistant { get; }
        [NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
        MultiSelectRequestModelHavingSelectedValuesWithKey DataloadNotificationJurisdictions { get; }
        [NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
        MultiSelectRequestModelHavingSelectedValuesWithKey SummaryReportJurisdictions { get; }
        bool IsLitigationAttorney { get; }
    }
}