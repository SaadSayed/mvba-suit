using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit
{
    public interface IHavePopulateSuitCaseDefendantFields : IAmValidatable
    {
        [NotNull, ValidationRequireNonEmpty]
        string Name { get; }
        [CanBeNull]
        string Alias { get; }
        [CanBeNull]
        string Information { get; }
        [CanBeNull, ValidationType(FieldValidationType.Email), ValidationReplaceEmptyStringWithNull]
        string ServiceEmail { get; }
        [CanBeNull]
        string GivenName { get; }
        [CanBeNull]
        string MiddleName { get; }
        [CanBeNull]
        string Surname { get; }
        [CanBeNull]
        string NameSuffix { get; }
        [CanBeNull]
        string ServiceParty { get; }
        [CanBeNull]
        string SpecialInstructions { get; }
        [CanBeNull]
        string LienReference { get; }
        [CanBeNull, ValidationType(typeof(State))]
        DropDownListRequestModelHavingSelectedValueWithKey BusinessIncorporationState { get; }
        [CanBeNull]
        AngularPhoneModel Phone { get; }
        [CanBeNull]
        AddressRequestModel MailingAddress { get; }
        [CanBeNull, ValidationType(typeof(BusinessStatus))]
        DropDownListRequestModelHavingSelectedValueWithKey BusinessStatus { get; }
        [CanBeNull]
        AddressRequestModel ServiceAddress { get; }
        [NotNull, ValidationType(typeof(SuitDefendantType))]
        DropDownListRequestModelHavingSelectedValueWithKey DefendantType { get; }
        [NotNull, ValidationType(typeof(Capacity))]
        DropDownListRequestModelHavingSelectedValueWithKey Capacity { get; }
        [CanBeNull, ValidationType(typeof(SecretaryOfStateType))]
        DropDownListRequestModelHavingSelectedValueWithKey SecretaryOfStateType { get; }
        [CanBeNull, ValidationType(typeof(ServicePartyType))]
        DropDownListRequestModelHavingSelectedValueWithKey ServicePartyType { get; }
        [NotNull, ValidationType(typeof(ServiceType))]
        DropDownListRequestModelHavingSelectedValueWithKey ServiceType { get; }
        [CanBeNull]
        IList<SelectedValueWithIdAndSelected> DefendantTracts { get; }
        bool HasMailingAddress { get; }
    }
}