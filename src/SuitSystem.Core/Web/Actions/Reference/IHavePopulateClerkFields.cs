using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    public interface IHavePopulateClerkFields : IAmValidatable
    {
        [CanBeNull]
        RequestUsAddressModel Address { get; }
        [CanBeNull, ValidationType(typeof(CourtesyTitleType))]
        string CourtesyTitleTypeKey { get; }
        [CanBeNull]
        RequestPhoneModel Fax { get; }
        [CanBeNull]
        RequestPhoneModel Phone { get; }
        [NotNull, ValidationRequireNonEmpty]
        string Name { get; }
    }
}