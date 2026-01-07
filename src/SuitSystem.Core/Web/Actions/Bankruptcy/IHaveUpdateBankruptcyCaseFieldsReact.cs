using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    public interface IHaveUpdateBankruptcyCaseFieldsReact : IHavePopulateBankruptcyCaseFieldsReact
    {
        [CanBeNull, ValidationMapsToDomainObjectField(nameof(BankruptcyCase.CaseAlert), true)]
        string CaseAlert { get; set; }
        [CanBeNull, ValidationType(typeof(BankruptcyStatusType)), ValidationMapsToDomainObjectField(nameof(BankruptcyCase.Status), true)]
        string StatusKey { get; set; }
        [CanBeNull, ValidationType(typeof(Attorney), FieldValidationType.DomainTypeKey), ValidationMapsToDomainObjectField(nameof(BankruptcyCase.SigningAttorney), true), ValidationIsNotPrimaryKeyForThisRequest]
        string SigningAttorneyKey { get; set; }
        [NotNull, ValidationType(typeof(AssetType))]
        string AssetTypeKey { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string ChapterConversionDate { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string StatusDate { get; set; }
    }
}