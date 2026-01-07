using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class AttorneyAngularModel : IHaveAlert, IHaveValidation, IHavePopulateNonMvbaAttorneyFields
    {
        public string SearchBarNumber { get; set; }
        public string BarNumber { get; set; }
        public string SignatureEmail { get; set; }
        public string GivenName { get; set; }
        public string Surname { get; set; }
        public string SearchName { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string SignatureName { get; set; }
        public string AddressInString { get; set; }
        public string EFileTexasServiceContactGuid { get; set; }
        public DropDownListModel EFileTexasGuid { get; set; }
        public string Id { get; set; }
        public bool IsMale => Gender == "M";
        public bool IsFemale => Gender == "F";
        public string EFileTexasServiceContactEmail { get; set; }
        public DateTime? EFileTexasServiceContactLastUpdated { get; set; }
        public AngularPhoneModel Fax { get; set; }
        public AngularPhoneModel Phone { get; set; }
        public string FirmName { get; set; }
        public AngularUsAddressModel Address { get; set; } = new AngularUsAddressModel();
        public bool IsDefaultBankruptcyAttorney { get; set; }
        public bool IsDeactivated { get; set; }
        public bool IsLitigationAttorney { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }

    public interface IHavePopulateNonMvbaAttorneyFields : IAmValidatable
    {
        [TsNull, CanBeNull]
        string Name { get; }
        [TsNull, CanBeNull]
        string BarNumber { get; }
        [TsNull, CanBeNull]
        string FirmName { get; }
        [TsNull, CanBeNull]
        AngularPhoneModel Fax { get; }
        [TsNull, CanBeNull]
        AngularPhoneModel Phone { get; }
        [TsNull, CanBeNull]
        AngularUsAddressModel Address { get; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Email)]
        string Email { get; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Email)]
        string EFileTexasServiceContactEmail { get; }
        [TsNull, CanBeNull]
        string EFileTexasServiceContactGuid { get; }
        [TsNull, CanBeNull]
        DateTime? EFileTexasServiceContactLastUpdated { get; }
    }
}