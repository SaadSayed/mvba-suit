using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    public interface IHavePopulateCommonDefendantFieldsReact : IAmValidatable
    {
        [NotNull, ValidationRequireNonEmpty]
        string Name { get; }
        [CanBeNull]
        string Alias { get; }
        [CanBeNull]
        string Information { get; }
        [CanBeNull, ValidationType(typeof(State)), ValidationFieldLabel("Business State"), ValidationReplaceEmptyStringWithNull]
        string BusinessIncorporationStateKey { get; }
        [CanBeNull]
        string LienReference { get; }
        [CanBeNull]
        string SpecialInstructions { get; }
        [CanBeNull]
        RequestPhoneModel Phone { get; }
        [CanBeNull, ValidationType(typeof(CommonServiceParty)), ValidationMapsToDomainObjectField(nameof(CommonDefendant.CommonServiceParty)), ValidationReplaceEmptyStringWithNull]
        string CommonServicePartyId { get; }
        [CanBeNull]
        RequestGlobalAddressModel MailingAddress { get; }
        [CanBeNull]
        RequestGlobalAddressModelWithCounty ServiceAddress { get; }
        [CanBeNull, ValidationType(typeof(BusinessStatus)), ValidationReplaceEmptyStringWithNull]
        string BusinessStatusKey { get; }
        [NotNull, ValidationType(typeof(Capacity)), ValidationReplaceEmptyStringWithNull]
        string CapacityKey { get; }
        [NotNull, ValidationType(typeof(SuitDefendantType)), ValidationReplaceEmptyStringWithNull]
        string DefendantTypeKey { get; }
        [CanBeNull, ValidationType(typeof(SecretaryOfStateType)), ValidationReplaceEmptyStringWithNull]
        string SecretaryOfStateTypeKey { get; }
        [CanBeNull]
        string ServiceParty { get; }
        [NotNull, ValidationType(typeof(ServicePartyType)), ValidationReplaceEmptyStringWithNull]
        string ServicePartyTypeKey { get; }
        [NotNull, ValidationType(typeof(ServiceType)), ValidationReplaceEmptyStringWithNull]
        string ServiceTypeKey { get; }
        [NotNull, ValidationRequireNonEmpty]
        string Description { get; }
    }
}