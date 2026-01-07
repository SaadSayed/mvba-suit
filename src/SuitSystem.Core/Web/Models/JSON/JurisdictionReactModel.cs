using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class JurisdictionBTotalsBucketPriorityReactModel
    {
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel Bucket { get; set; } = new KeyAndDescriptionReactModel();
        public int DisplayOrderNumber { get; set; }

    }
    [ExportTsInterface]
    public class JurisdictionReactModel
    {
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public string ContractSortName { get; set; } = "";
        [TsNotNull, NotNull]
        public string JurisdictionCode { get; set; } = "";
        [TsNotNull, NotNull]
        public IList<JurisdictionBTotalsBucketPriorityReactModel> BTotalsBucketPriorities { get; set; } = new List<JurisdictionBTotalsBucketPriorityReactModel>();
        [TsNotNull, NotNull]
        public IList<KeyAndDescriptionReactModel> SummaryReportRecipients { get; set; } = new List<KeyAndDescriptionReactModel>();
        [TsNotNull, NotNull]
        public IList<KeyAndDescriptionReactModel> DataloadNotificationRecipients { get; set; } = new List<KeyAndDescriptionReactModel>();
        public bool SendSummaryReportQuarterly { get; set; }
        public bool IncludeSuitFeesForMassMail { get; set; }
        [TsNotNull, NotNull]
        public ReactUsAddressModel AlternateReturnAddress { get; set; } = new ReactUsAddressModel();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel ClientSoftware { get; set; } = new KeyAndDescriptionReactModel();
        // [TsNotNull, NotNull]
        // public string DefaultDataloadCodeMappingCode { get; set; } = "";
        [TsNotNull, NotNull]
        public string Key { get; set; } = "";
        [TsNotNull, NotNull]
        public string ContractLongName { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel County { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public string CollectionOfficerTitle { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel CollectionOfficerCourtesyTitle { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public string CollectionOfficerName { get; set; } = "";
        [TsNotNull, NotNull]
        public string CollectionOfficerSurname { get; set; } = "";
        public bool Inactive { get; set; }
        [TsNotNull, NotNull]
        public ReactPhoneModel Phone { get; set; } = new ReactPhoneModel();
        [TsNotNull, NotNull]
        public ReactUsAddressModel AlternateAddress { get; set; } = new ReactUsAddressModel();
        [TsNotNull, NotNull]
        public ReactUsAddressModel MailingAddress { get; set; } = new ReactUsAddressModel();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel BaseTaxType { get; set; } = new KeyAndDescriptionReactModel();
        public bool CollectsTitleResearchFee { get; set; }
        public bool CreateTaxSchedule { get; set; }
        public bool GenerateLisPendens { get; set; }
        [TsNotNull, NotNull]
        public string MvbaContactPerson { get; set; } = "";
        [TsNotNull, NotNull]
        public string PlaintiffLongName { get; set; } = "";
        [TsNotNull, NotNull]
        public string TitleResearchFee { get; set; } = "";
        public int DisplayOrderNumber { get; set; }
        public bool SubjurisdictionsArePlaintiffs { get; set; }
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel BranchOffice { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel FieldOffice { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel LetterheadOffice { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel SuitContactOffice { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel SigningAttorney { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel SecondaryAttorney { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel LegalAssistant { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public string AlternatePhone { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel PaymentAddressType { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel TaxCalcRoundingType { get; set; } = new KeyAndDescriptionReactModel();
        public bool TaxCalcCombinePenaltyAndInterest { get; set; }
        public bool TaxCalcRoundMoisFeesSeparately { get; set; }
        public bool MayNotice { get; set; }
        public bool Client3311 { get; set; }
        public bool TaxLien { get; set; }
        public string ContractDate { get; set; }
        [TsNotNull, NotNull]
        public IList<KeyAndDescriptionReactModel> Subjurisdictions { get; set; } = new List<KeyAndDescriptionReactModel>();
        [TsNotNull, NotNull]
        public IList<KeyAndDescriptionReactModel> FilingCounties { get; set; } = new List<KeyAndDescriptionReactModel>();
        [TsNotNull, NotNull]
        public string NumberOfDaysToPostDateLetters { get; set; } = "";
        public bool TacLetterCopies { get; set; }
        public bool CoverLetterToTac { get; set; }
        public bool SendIntervenorPetition { get; set; }
        [TsNotNull, NotNull]
        public string SuitProcessingInstructions { get; set; } = "";
        public bool TacPetitionCopy { get; set; }
        public bool IgnoreClientSuitCauseNumber { get; set; }
        public bool IgnoreClientBankruptcyCodes { get; set; }
        [TsNotNull, NotNull]
        public ReactPhoneModel SuitAlternatePhone { get; set; } = new ReactPhoneModel();
        public bool IsTaxCollectionJurisdiction { get; set; }
        public bool IsLitigationJurisdiction { get; set; }
        [TsNotNull, NotNull]
        public string LitigationClientName { get; set; } = "";
        [TsNotNull, NotNull]
        public string AppraisalOfficerTitle { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel AppraisalOfficerCourtesyTitle { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public string AppraisalOfficerName { get; set; } = "";
        [TsNotNull, NotNull]
        public string AppraisalOfficerSurname { get; set; } = "";
        [TsNotNull, NotNull]
        public string AppraisalLitigationContractDate { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel EntityType { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public string LitigationOfficerName { get; set; } = "";

        [TsNotNull, NotNull]
        public string LitigationARBName { get; set; } = "";
        [TsNotNull, NotNull]
        public string LitigationJudgmentVersion { get; set; } = "";
        [TsNotNull, NotNull]
        public string LitigationPropertyTableVersion { get; set; } = "";
        [TsNotNull, NotNull]
        public string LitigationClientAcronym { get; set; } = "";
        [TsNotNull, NotNull]
        public ReactUsAddressModel BankruptcyReturnAddress { get; set; } = new ReactUsAddressModel();
        [TsNotNull, NotNull]
        public string JurisdictionDataloadComment { get; set; } = "";
    }
}