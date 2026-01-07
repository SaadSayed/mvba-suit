using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{

    public interface IHavePopulateUSAttorneyFieldsAngular : IAmValidatable
    {
        [NotNull]
        AddressRequestModel Address { get; }
        [NotNull]
        DropDownListRequestModelHavingSelectedValueWithKey CourtDistrict { get; }
        [NotNull, ValidationRequireNonEmpty]
        string CourtDivision { get; }
    }
}