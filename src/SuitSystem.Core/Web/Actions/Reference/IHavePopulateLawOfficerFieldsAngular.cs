using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    public interface IHaveCreateLawOfficerFieldsAngular : IHavePopulateLawOfficerFieldsAngular
    {
        [NotNull, ValidationType(typeof(LawOfficerType))]
        DropDownListRequestModelHavingSelectedValueWithKey LawOfficerType { get; }
        [CanBeNull, ValidationType(FieldValidationType.Digits)]
        string PrecinctNumber { get; }
    }

    public interface IHavePopulateLawOfficerFieldsAngular : IAmValidatable
    {
        [CanBeNull]
        AddressRequestModel Address { get; }
        [CanBeNull]
        string Comment { get; }
        [NotNull, ValidationRequireNonEmpty]
        string Name { get; }
        [CanBeNull]
        string ContactName { get; }
        [NotNull]
        DropDownListRequestModelHavingSelectedValueWithId County { get; }
        [CanBeNull]
        string DeputyName { get; }
        [CanBeNull]
        AngularPhoneModel Fax { get; }
        [CanBeNull]
        AngularPhoneModel Phone { get; }
        bool IsServiceOfficer { get; }
    }

    public interface IHaveCreateLawOfficerFieldsReact : IHavePopulateLawOfficerFieldsReact
    {
        [NotNull, ValidationType(typeof(LawOfficerType))]
        string LawOfficerTypeKey { get; }
        [CanBeNull, ValidationType(FieldValidationType.Digits), ValidationReplaceEmptyStringWithNull]
        string PrecinctNumber { get; }
        [NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeKey)]
        string CountyKey { get; }
    }

    public interface IHavePopulateLawOfficerFieldsReact : IAmValidatable
    {
        [CanBeNull]
        RequestUsAddressModel Address { get; }
        [CanBeNull]
        string Comment { get; }
        [NotNull, ValidationRequireNonEmpty]
        string Name { get; }
        [CanBeNull]
        string ContactName { get; }
        [CanBeNull]
        string DeputyName { get; }
        [CanBeNull]
        RequestPhoneModel Fax { get; }
        [CanBeNull]
        RequestPhoneModel Phone { get; }
        bool IsServiceOfficer { get; }
    }
}