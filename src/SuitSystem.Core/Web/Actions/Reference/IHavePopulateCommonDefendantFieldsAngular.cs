using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{

    public interface IHavePopulateCommonDefendantFieldsAngular : IAmValidatable
    {
        [NotNull, ValidationRequireNonEmpty]
        string Name { get; }
        [CanBeNull]
        string Alias { get; }
        [CanBeNull]
        string Information { get; }
        [CanBeNull, ValidationType(typeof(State)), ValidationFieldLabel("Business State")]
        DropDownListRequestModelHavingSelectedValueWithKey BusinessIncorporationState { get; }
        [CanBeNull]
        string LienReference { get; }
        [CanBeNull]
        string SpecialInstructions { get; }
        [CanBeNull]
        AngularPhoneModel Phone { get; }
        [CanBeNull, ValidationType(typeof(CommonServiceParty)), ValidationMapsToDomainObjectField(nameof(CommonDefendant.CommonServiceParty))]
        string CommonServicePartyId { get; }
        [CanBeNull]
        AddressRequestModel MailingAddress { get; }
        [CanBeNull]
        AddressRequestModel ServiceAddress { get; }
        [CanBeNull, ValidationType(typeof(BusinessStatus))]
        DropDownListRequestModelHavingSelectedValueWithKey BusinessStatus { get; }
        [CanBeNull, ValidationType(typeof(Capacity))]
        DropDownListRequestModelHavingSelectedValueWithKey Capacity { get; }
        [CanBeNull, ValidationType(typeof(SuitDefendantType))]
        DropDownListRequestModelHavingSelectedValueWithKey DefendantType { get; }
        [CanBeNull, ValidationType(typeof(SecretaryOfStateType))]
        DropDownListRequestModelHavingSelectedValueWithKey SecretaryOfStateType { get; }
        [CanBeNull]
        string ServiceParty { get; }
        [CanBeNull, ValidationType(typeof(ServicePartyType))]
        DropDownListRequestModelHavingSelectedValueWithKey ServicePartyType { get; }
        [CanBeNull, ValidationType(typeof(ServiceType))]
        DropDownListRequestModelHavingSelectedValueWithKey ServiceType { get; }
        [NotNull, ValidationRequireNonEmpty]
        string Description { get; }
    }
}