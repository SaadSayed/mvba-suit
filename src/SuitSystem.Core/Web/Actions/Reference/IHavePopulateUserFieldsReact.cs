using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    public interface IHavePopulateUserFieldsReact : IHaveUserPermissions
    {
        [CanBeNull, ValidationType(FieldValidationType.Email), ValidationReplaceEmptyStringWithNull]
        string EFileTexasEmail { get; }
        [NotNull, ValidationType(typeof(Office), FieldValidationType.DomainTypeKey)]
        string OfficeKey { get; }
        [CanBeNull, ValidationType(typeof(CourtesyTitleType)), ValidationReplaceEmptyStringWithNull]
        string CourtesyTitleKey { get; }
        bool Active { get; }
        [NotNull, ValidationRequireNonEmpty]
        string FirstName { get; }
        [CanBeNull]
        string MiddleName { get; }
        [NotNull, ValidationRequireNonEmpty]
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
        RequestPhoneModel Phone { get; }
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
        [CanBeNull, ValidationType(typeof(Gender)), ValidationReplaceEmptyStringWithNull]
        string GenderKey { get; }
        [CanBeNull, ValidationType(FieldValidationType.Email), ValidationReplaceEmptyStringWithNull]
        string SignatureEmail { get; }
        [CanBeNull]
        string EFileTexasServiceContactGuid { get; }
        [CanBeNull]
        string EFileTexasGuid { get; }
        [CanBeNull, ValidationType(FieldValidationType.Email), ValidationReplaceEmptyStringWithNull]
        string EFileTexasServiceContactEmail { get; }
        bool IsSuitLegalAssistant { get; }
        [CanBeNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)] // json deserialization will set it to null if empty
        IList<string> DataloadNotificationJurisdictionKeys { get; }
        [CanBeNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)] // json deserialization will set it to null if empty
        IList<string> SummaryReportJurisdictionKeys { get; }
        bool IsLitigationAttorney { get; }
    }
}