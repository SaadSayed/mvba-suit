using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{

    public interface IHavePopulateSaleTractFields : IAmValidatable
    {
        [CanBeNull, ValidationType(typeof(TractSaleStatus))]
        DropDownListRequestModelHavingSelectedValueWithKey Status { get; }
        [NotNull, ValidationType(FieldValidationType.NonNegativeDollarAmount)]
        string MinimumBid { get; }
        [CanBeNull]
        string Trustee { get; set; }
        [CanBeNull]
        AddressRequestModel PurchaserAddress { get; }
        [CanBeNull, ValidationType(FieldValidationType.NonNegativeDollarAmount)]
        string PurchasePrice { get; }
        [CanBeNull]
        string PurchaserName { get; }
    }
}