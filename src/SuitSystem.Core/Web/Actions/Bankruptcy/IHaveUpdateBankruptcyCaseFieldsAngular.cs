using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{

    public interface IHaveUpdateBankruptcyCaseFieldsAngular : IHavePopulateBankruptcyCaseFieldsAngular
    {
        [CanBeNull]
        string CaseAlert { get; set; }
        [CanBeNull, ValidationType(typeof(BankruptcyStatusType)), ValidationMapsToDomainObjectField(nameof(BankruptcyCase.Status), true)]
        DropDownListRequestModelHavingSelectedValueWithKey Status { get; set; }
        [CanBeNull, ValidationType(typeof(Attorney), FieldValidationType.DomainTypeId), ValidationMapsToDomainObjectField(nameof(BankruptcyCase.SigningAttorney), true)]
        DropDownListRequestModelHavingSelectedValueWithId SigningAttorney { get; set; }
        [CanBeNull, ValidationType(typeof(AssetType))]
        DropDownListRequestModelHavingSelectedValueWithKey Asset { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string ChapterConversionDate { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string StatusDate { get; set; }
    }
}