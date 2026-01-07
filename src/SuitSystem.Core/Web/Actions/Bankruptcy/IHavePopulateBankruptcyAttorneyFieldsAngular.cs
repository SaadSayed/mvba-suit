using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{

    public interface IHavePopulateBankruptcyAttorneyFieldsAngular : IAmValidatable
    {
        [NotNull, ValidationRequireNonEmpty]
        string Name { get; }
        [CanBeNull]
        string FirmName { get; }
        [CanBeNull, ValidationType(FieldValidationType.Email), ValidationReplaceEmptyStringWithNull]
        string Email { get; }
        [CanBeNull]
        AngularPhoneModel Phone { get; }
        [CanBeNull]
        AngularPhoneModel Fax { get; }
        [CanBeNull]
        AddressRequestModel Address { get; }
        [CanBeNull, ValidationType(typeof(BankruptcyServiceType))]
        string ServiceTypeKey { get; }
        [CanBeNull, ValidationType(typeof(BankruptcyParticipantStatus))]
        string StatusKey { get; }
        [CanBeNull]
        IList<SelectedValueWithIdAndSelected> Participants { get; }
    }
    public interface IHavePopulateBankruptcyAttorneyFieldsReact : IAmValidatable
    {
        [NotNull, ValidationRequireNonEmpty]
        string Name { get; }
        [CanBeNull]
        string FirmName { get; }
        [CanBeNull, ValidationType(FieldValidationType.Email), ValidationReplaceEmptyStringWithNull]
        string Email { get; }
        [CanBeNull]
        RequestPhoneModel Phone { get; }
        [CanBeNull]
        RequestPhoneModel Fax { get; }
        [CanBeNull]
        RequestUsAddressModel Address { get; }
        [CanBeNull, ValidationType(typeof(BankruptcyServiceType))]
        string ServiceTypeKey { get; }
        [CanBeNull, ValidationType(typeof(Participant))]
        IList<string> LinkedParticipants { get; }
    }
}