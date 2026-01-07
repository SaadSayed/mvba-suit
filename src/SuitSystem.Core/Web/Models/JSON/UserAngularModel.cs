using System;

using SuitSystem.Core.Common;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class UserAngularModel : IHaveMessage, IHaveAlert, IHaveValidation
    {
        public bool Active { get; set; }
        public DropDownListModel Office { get; set; }

        public SemanticDropDownListModel CourtesyTitle { get; set; }
        public string FormattedAddress { get; set; }
        public AngularUsAddressModel Address { get; set; } = new AngularUsAddressModel();
        public string Id { get; set; }
        public string LoginName { get; set; }
        public string Email { get; set; }
        public string EFileTexasPassword { get; set; }
        public string EFileTexasEmail { get; set; }
        public string SignatureEmail { get; set; }
        public bool IsAttorney { get; set; }
        public bool IsSuitLegalAssistant { get; set; }
        public bool IsLitigationLegalAssistant { get; set; }
        public bool CanChangeBankruptcies { get; set; }
        public bool CanChangeFilingStatus { get; set; }
        public bool CanChangeLookupData { get; set; }
        public bool CanChangeBankruptcyLookupData { get; set; }
        public bool CanDeleteFile { get; set; }
        public bool CanRequestMassMail { get; set; }
        public bool CanChangeOtherUserComments { get; set; }
        public bool CanSendLastAction { get; set; }
        public bool CanManageDataloads { get; set; }
        public bool CanImportHolds { get; set; }
        public bool CanSeeOthersEFilingsInTheMasterList { get; set; }
        public bool CanChangeTEAData { get; set; }
        public string Key { get; set; }
        public bool HasImage { get; set; }
        public string ImagePath { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string NameSuffix { get; set; }
        public string Title { get; set; }
        public string BarNumber { get; set; }
        public DateTime? NotaryExpiration { get; set; }
        public string SignatureName { get; set; }
        public string SignatureFontLetter { get; set; }
        public AngularPhoneModel Phone { get; set; }
        public string PreferredName { get; set; }
        public string Initials { get; set; }
        public string Name { get; set; }
        public bool IsAdmin { get; set; }
        public MultiSelectModel DataloadNotificationJurisdictions { get; set; } = new MultiSelectModel();
        public DropDownListModel Alias { get; set; }
        public SemanticDropDownListModel Gender { get; set; }
        public string EFileTexasServiceContactGuid { get; set; }
        public DropDownListModel EFileTexasGuid { get; set; }
        public string EFileTexasServiceContactEmail { get; set; }
        public bool CanDeactivateCase { get; set; }
        public bool CanEditAccountTaxes { get; set; }
        public MultiSelectModel SummaryReportJurisdictions { get; set; } = new MultiSelectModel();
        public bool CanImpersonatePermissions { get; set; }
        public bool CanViewLitigation { get; set; }
        public bool CanChangeLitigation { get; set; }
        public string OriginalLoginName { get; set; }
        public bool IsLitigationAttorney { get; set; }
        public string AttorneyId { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}