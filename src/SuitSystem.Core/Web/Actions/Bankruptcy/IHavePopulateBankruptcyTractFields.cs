using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    public interface IHavePopulateBankruptcyTractFields : IAmValidatable
    {
        [CanBeNull, ValidationMapsToDomainObjectField(nameof(BankruptcyTract.LegalDescription))]
        string PropertyDescription { get; set; }
        [CanBeNull]
        string AssessedName { get; set; }
        [NotNull, ValidationRequireNonEmpty]
        string AccountNumber { get; set; }

        [NotNull, ValidationType(typeof(PropertyAccountType))]
        string PropertyTypeKey { get; set; }
        [CanBeNull]
        RequestUsAddressModel SitusAddress { get; set; }

    }
    public interface IHavePopulateBankruptcyTractFieldsAngular : IAmValidatable
    {
        [CanBeNull]
        string LegalDescription { get; set; }
        [CanBeNull]
        string AssessedName { get; set; }
        [NotNull, ValidationRequireNonEmpty]
        string AccountNumber { get; set; }

        [CanBeNull, ValidationType(typeof(PropertyAccountType))]
        DropDownListRequestModelHavingSelectedValueWithKey PropertyType { get; set; }
        [CanBeNull]
        AddressRequestModel SitusAddress { get; set; }

        int DisplayOrderNumber { get; set; }
    }
}