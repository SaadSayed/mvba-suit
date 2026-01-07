using System.Collections.Generic;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class JurisdictionAngularModel : IHaveAlert, IHaveValidation
    {
        public int Id { get; set; }
        public string ContractSortName { get; set; }
        public string JurisdictionCode { get; set; }
        public List<KeyValue> SelectedBucketPriorities { get; set; } = new List<KeyValue>();
        public MultiSelectModel SummaryReportRecipients { get; set; } = new MultiSelectModel();
        public MultiSelectModel DataloadNotificationRecipients { get; set; } = new MultiSelectModel();
        public bool SendSummaryReportQuarterly { get; set; }
        public bool IncludeSuitFeesForMassMail { get; set; }
        public AngularUsAddressModel AlternateReturnAddress { get; set; } = new AngularUsAddressModel();
        public SemanticDropDownListModel ClientSoftware { get; set; } = new SemanticDropDownListModel();
        public string SavedClientSoftware { get; set; }
        public string DefaultDataloadCodeMappingCode { get; set; }
        public string Key { get; set; }
        public string ContractLongName { get; set; }
        public DropDownListModel County { get; set; }
        public string CollectionOfficerTitle { get; set; }
        public SemanticDropDownListModel CollectionOfficerCourtesyTitle { get; set; }
        public string CollectionOfficerName { get; set; }
        public string CollectionOfficerSurname { get; set; }
        public bool Inactive { get; set; }
        public AngularPhoneModel Phone { get; set; }
        public AngularUsAddressModel AlternateAddress { get; set; }
        public AngularUsAddressModel BankruptcyReturnAddress { get; set; }
        public AngularUsAddressModel MailingAddress { get; set; }
        public SemanticDropDownListModel BaseTaxType { get; set; }
        public bool CollectsTitleResearchFee { get; set; }
        public bool CreateTaxSchedule { get; set; }
        public bool GenerateLisPendens { get; set; }
        public string MvbaContactPerson { get; set; }
        public string PlaintiffLongName { get; set; }
        public decimal? TitleResearchFee { get; set; }
        public int DisplayOrderNumber { get; set; }
        public bool SubjurisdictionsArePlaintiffs { get; set; }
        public DropDownListModel BranchOffice { get; set; }
        public DropDownListModel FieldOffice { get; set; }
        public DropDownListModel LetterheadOffice { get; set; }
        public DropDownListModel SuitContactOffice { get; set; }
        public DropDownListModel SigningAttorney { get; set; }
        public DropDownListModel SecondaryAttorney { get; set; }
        public SemanticDropDownListModel LegalAssistant { get; set; }
        public string AlternatePhone { get; set; }
        public SemanticDropDownListModel PaymentAddressType { get; set; }
        public SemanticDropDownListModel TaxCalcRoundingType { get; set; }
        public bool TaxCalcCombinePenaltyAndInterest { get; set; }
        public bool TaxCalcRoundMoisFeesSeparately { get; set; }
        public bool MayNotice { get; set; }
        public bool Client3311 { get; set; }
        public bool TaxLien { get; set; }
        public string ContractDate { get; set; }
        public List<SubjurisdictionListItemModel> Subjurisdictions { get; set; }
        public List<SubjurisdictionListItemModel> InactiveSubjurisdictions { get; set; }
        public MultiSelectModel FilingCounties { get; set; }
        public int NumberOfDaysToPostDateLetters { get; set; }
        public bool TacLetterCopies { get; set; }
        public bool CoverLetterToTac { get; set; }
        public bool SendIntervenorPetition { get; set; }
        public string SuitProcessingInstructions { get; set; }
        public bool TacPetitionCopy { get; set; }
        public string JurisdictionDataloadComment { get; set; }
        public bool IgnoreClientSuitCauseNumber { get; set; }
        public bool IgnoreClientBankruptcyCodes { get; set; }
        public AngularPhoneModel SuitAlternatePhone { get; set; }
        public bool IsTaxCollectionJurisdiction { get; set; }
        public bool IsLitigationJurisdiction { get; set; }
        public string LitigationClientName { get; set; }
        public string AppraisalOfficerTitle { get; set; }
        public SemanticDropDownListModel AppraisalOfficerCourtesyTitle { get; set; }
        public string AppraisalOfficerName { get; set; }
        public string AppraisalOfficerSurname { get; set; }
        public string AppraisalLitigationContractDate { get; set; }
        public string EntityTypeKey { get; set; }
        public string EntityTypeDescription { get; set; }
        public string LitigationOfficerName { get; set; }

        public string LitigationARBName { get; set; }
        public int? LitigationJudgmentVersion { get; set; }
        public int? LitigationPropertyTableVersion { get; set; }
        public string LitigationClientAcronym { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}