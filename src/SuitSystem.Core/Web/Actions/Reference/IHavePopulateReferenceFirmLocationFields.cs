using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{

    public interface IHavePopulateReferenceFirmLocationFields : IAmValidatable
    {
        [NotNull]
        RequestUsAddressModel Address { get; }
        [CanBeNull]
        RequestPhoneModel Phone { get; }
        [CanBeNull]
        RequestPhoneModel Fax { get; }
        bool Inactive { get; }
        [NotNull, ValidationRequireNonEmpty]
        string LocationName { get; }
        [NotNull, ValidationRequireNonEmpty]
        string ReferenceFirmControlNumber { get; }
    }
}