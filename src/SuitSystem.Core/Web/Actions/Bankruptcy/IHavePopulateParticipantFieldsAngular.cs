using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    public interface IHavePopulateParticipantFieldsAngular : IAmValidatable
    {
        [NotNull, ValidationType(typeof(BankruptcyParticipantType)), ValidationMapsToDomainObjectField(nameof(Participant.ParticipantType), ignoreNamedConstantValueCheck: true)]
        DropDownListRequestModelHavingSelectedValueWithKey ParticipantType { get; }
        [CanBeNull]
        string CustomParticipantType { get; }
        [NotNull, ValidationRequireNonEmpty]
        string Name { get; }
        [CanBeNull]
        AddressRequestModel Address { get; }
        bool IsProSe { get; }
        [NotNull, ValidationType(typeof(BankruptcyAttorney))]
        IList<SelectedValueWithIdAndSelected> Attorneys { get; }
        [NotNull]
        ParticipantRules Rules { get; }
        [CanBeNull]
        string SSN { get; }
        [CanBeNull]
        string CorporateTaxId { get; }
        [CanBeNull, ValidationType(FieldValidationType.Email), ValidationReplaceEmptyStringWithNull]
        string Email { get; }
        [CanBeNull, ValidationType(typeof(BankruptcyServiceType))]
        DropDownListRequestModelHavingSelectedValueWithKey ServiceType { get; }
        [CanBeNull]
        AngularPhoneModel Phone { get; }
        [CanBeNull]
        AngularPhoneModel Fax { get; }
        [CanBeNull]
        string AKAs { get; }
        [CanBeNull]
        string FKAs { get; }
    }
    public interface IHavePopulateParticipantFieldsReact : IAmValidatable
    {
        [NotNull, ValidationReplaceEmptyStringWithNull, ValidationMapsToDomainObjectField(nameof(Participant.CustomParticipantType), ignoreShouldHaveTsNotNullCheck:true)]
        string ParticipantType { get; }
        [NotNull, ValidationRequireNonEmpty, ValidationReplaceEmptyStringWithNull]
        string Name { get; }
        [CanBeNull]
        RequestUsAddressModel Address { get; }
        bool IsProSe { get; }
        [CanBeNull, ValidationType(typeof(BankruptcyAttorney))]
        IList<string> LinkedAttorneys { get; }
        [CanBeNull, ValidationReplaceEmptyStringWithNull, ValidationMapsToDomainObjectField(nameof(Participant.SSN))]
        string Ssn { get; }
        [CanBeNull, ValidationReplaceEmptyStringWithNull]
        string CorporateTaxId { get; }
        [CanBeNull, ValidationType(FieldValidationType.Email), ValidationReplaceEmptyStringWithNull]
        string Email { get; }
        [CanBeNull, ValidationType(typeof(BankruptcyServiceType)), ValidationReplaceEmptyStringWithNull]
        string ServiceTypeKey { get; }
        [CanBeNull]
        RequestPhoneModel Phone { get; }
        [CanBeNull]
        RequestPhoneModel Fax { get; }
        [CanBeNull]
        IList<string> AKAs { get; }
        [CanBeNull]
        IList<string> FKAs { get; }
    }
}