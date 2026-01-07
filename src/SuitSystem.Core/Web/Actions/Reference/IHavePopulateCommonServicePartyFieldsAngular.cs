using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{

    public interface IHavePopulateCommonServicePartyFieldsAngular : IAmValidatable
    {
        [CanBeNull, ValidationMapsToDomainObjectField(nameof(CommonServiceParty.ServiceAddress), true)]
        AddressRequestModel ServiceAddress { get; }
        [NotNull, ValidationRequireNonEmpty]
        string Description { get; }
        [NotNull, ValidationType(typeof(ServicePartyType))]
        DropDownListRequestModelHavingSelectedValueWithKey ServicePartyType { get; }
    }
    public interface IHavePopulateCommonServicePartyFieldsReact : IAmValidatable
    {
        [NotNull, ValidationMapsToDomainObjectField(nameof(CommonServiceParty.ServiceAddress), true)]
        RequestGlobalAddressModelWithCounty ServiceAddress { get; }
        [NotNull, ValidationRequireNonEmpty]
        string Description { get; }
        [NotNull, ValidationType(typeof(ServicePartyType))]
        string ServicePartyTypeKey { get; }
        [CanBeNull]
        string ServiceParty { get; set; }
    }
}