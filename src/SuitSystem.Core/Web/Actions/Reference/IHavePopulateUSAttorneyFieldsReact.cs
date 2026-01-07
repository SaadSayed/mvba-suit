using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    public interface IHavePopulateUSAttorneyFieldsReact : IAmValidatable
    {
        [NotNull]
        RequestUsAddressModelWithCounty Address { get; }
        [NotNull, ValidationMapsToDomainObjectField(nameof(USAttorney.District))]
        string CourtDistrict { get; }
        [NotNull, ValidationRequireNonEmpty, ValidationMapsToDomainObjectField(nameof(USAttorney.Division))]
        string CourtDivision { get; }
    }
}