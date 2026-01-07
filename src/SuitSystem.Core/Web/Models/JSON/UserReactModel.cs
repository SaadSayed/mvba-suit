using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class UserReactModel
    {
        public bool Active { get; set; }
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel Office { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel CourtesyTitle { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public ReactUsAddressModel Address { get; set; } = new ReactUsAddressModel();
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public string LoginName { get; set; } = "";
        [TsNotNull, NotNull]
        public string Email { get; set; } = "";
        [TsNotNull, NotNull]
        public string EFileTexasPassword { get; set; } = "";
        [TsNotNull, NotNull]
        public string EFileTexasEmail { get; set; } = "";
        [TsNotNull, NotNull]
        public string SignatureEmail { get; set; } = "";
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
        [TsNotNull, NotNull]
        public string Key { get; set; } = "";
        public bool HasImage { get; set; }
        [TsNotNull, NotNull]
        public string ImagePath { get; set; } = "";
        [TsNotNull, NotNull]
        public string FirstName { get; set; } = "";
        [TsNotNull, NotNull]
        public string LastName { get; set; } = "";
        [TsNotNull, NotNull]
        public string MiddleName { get; set; } = "";
        [TsNotNull, NotNull]
        public string NameSuffix { get; set; } = "";
        [TsNotNull, NotNull]
        public string Title { get; set; } = "";
        [TsNotNull, NotNull]
        public string BarNumber { get; set; } = "";
        [TsNotNull, NotNull]
        public string NotaryExpiration { get; set; } = "";
        [TsNotNull, NotNull]
        public string SignatureName { get; set; } = "";
        [TsNotNull, NotNull]
        public string SignatureFontLetter { get; set; } = "";
        [TsNotNull, NotNull]
        public ReactPhoneModel Phone { get; set; } = new ReactPhoneModel();
        [TsNotNull, NotNull]
        public string PreferredName { get; set; } = "";
        [TsNotNull, NotNull]
        public string Initials { get; set; } = "";
        [TsNotNull, NotNull]
        public string Name { get; set; } = "";
        public bool IsAdmin { get; set; }
        [TsNotNull, NotNull]
        public IList<KeyAndDescriptionReactModel> DataloadNotificationJurisdictions { get; set; } = new List<KeyAndDescriptionReactModel>();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel Alias { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel Gender { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public string EFileTexasServiceContactGuid { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel EFileTexasGuid { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public string EFileTexasServiceContactEmail { get; set; } = "";
        public bool CanDeactivateCase { get; set; }
        public bool CanEditAccountTaxes { get; set; }
        [TsNotNull, NotNull]
        public IList<KeyAndDescriptionReactModel> SummaryReportJurisdictions { get; set; } = new List<KeyAndDescriptionReactModel>();
        public bool CanImpersonatePermissions { get; set; }
        [TsNotNull, NotNull]
        public string OriginalLoginName { get; set; } = "";
        public bool IsLitigationAttorney { get; set; }
        [TsNotNull, NotNull]
        public string AttorneyId { get; set; } = "";
        public bool CanChangeBTotalsBuckets { get; set; }
    }
}