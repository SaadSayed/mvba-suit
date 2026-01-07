using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{

    public interface IHavePopulateJurisdictionFieldsAngular : IAmValidatable
    {
        bool IsTaxCollectionJurisdiction { get; }
        [NotNull, ValidationRequireNonEmpty]
        string JurisdictionCode { get; }
        bool IsLitigationJurisdiction { get; }
        [CanBeNull]
        string LitigationClientName { get; }
        [CanBeNull]
        string LitigationOfficerName { get; }
        bool SendSummaryReportQuarterly { get; }
        bool IncludeSuitFeesForMassMail { get; }
        [CanBeNull]
        AddressRequestModel AlternateReturnAddress { get; }
        [CanBeNull, ValidationType(typeof(ClientSoftwareType))]
        DropDownListRequestModelHavingSelectedValueWithKey ClientSoftware { get; }
        [NotNull]
        string ContractLongName { get; }
        [NotNull, ValidationRequireNonEmpty]
        string ContractSortName { get; }
        [NotNull]
        DropDownListRequestModelHavingSelectedValueWithId County { get; }
        [CanBeNull]
        string CollectionOfficerTitle { get; }
        [CanBeNull, ValidationType(typeof(CourtesyTitleType))]
        DropDownListRequestModelHavingSelectedValueWithKey CollectionOfficerCourtesyTitle { get; }
        [CanBeNull]
        string CollectionOfficerName { get; }
        [CanBeNull]
        string CollectionOfficerSurname { get; }
        [CanBeNull]
        string AppraisalOfficerTitle { get; }
        [CanBeNull, ValidationType(typeof(CourtesyTitleType))]
        DropDownListRequestModelHavingSelectedValueWithKey AppraisalOfficerCourtesyTitle { get; }
        [CanBeNull]
        string AppraisalOfficerName { get; }
        [CanBeNull]
        string AppraisalOfficerSurname { get; }
        [CanBeNull]
        AngularPhoneModel Phone { get; }
        [CanBeNull]
        string AlternatePhone { get; }
        [CanBeNull]
        AddressRequestModel AlternateAddress { get; }
        [CanBeNull]
        AddressRequestModel BankruptcyReturnAddress { get; }
        [CanBeNull]
        AddressRequestModel MailingAddress { get; }
        [CanBeNull, ValidationType(typeof(BaseTaxType))]
        DropDownListRequestModelHavingSelectedValueWithKey BaseTaxType { get; }
        bool CollectsTitleResearchFee { get; }
        bool CreateTaxSchedule { get; }
        bool GenerateLisPendens { get; }
        [CanBeNull]
        string MvbaContactPerson { get; }
        [CanBeNull]
        string PlaintiffLongName { get; }
        decimal? TitleResearchFee { get; }
        int DisplayOrderNumber { get; }
        bool SubjurisdictionsArePlaintiffs { get; }
        [CanBeNull]
        DropDownListRequestModelHavingSelectedValueWithKey BranchOffice { get; }
        [CanBeNull]
        DropDownListRequestModelHavingSelectedValueWithKey FieldOffice { get; }
        [CanBeNull]
        DropDownListRequestModelHavingSelectedValueWithKey SuitContactOffice { get; }
        [CanBeNull]
        DropDownListRequestModelHavingSelectedValueWithKey LetterheadOffice { get; }
        [CanBeNull]
        DropDownListRequestModelHavingSelectedValueWithKey SigningAttorney { get; }
        [CanBeNull]
        DropDownListRequestModelHavingSelectedValueWithKey SecondaryAttorney { get; }
        [CanBeNull]
        DropDownListRequestModelHavingSelectedValueWithKey LegalAssistant { get; }
        [CanBeNull]
        AngularPhoneModel SuitAlternatePhone { get; }
        [CanBeNull, ValidationType(typeof(PaymentAddressType))]
        DropDownListRequestModelHavingSelectedValueWithKey PaymentAddressType { get; }
        bool MayNotice { get; }
        bool Client3311 { get; }
        bool TaxLien { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string ContractDate { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string AppraisalLitigationContractDate { get; }
        int NumberOfDaysToPostDateLetters { get; }
        bool TacLetterCopies { get; }
        bool CoverLetterToTac { get; }
        bool SendIntervenorPetition { get; }
        bool TacPetitionCopy { get; }
        [NotNull, ValidationType(typeof(JurisdictionEntityType)), ValidationFieldLabel("Entity Type")]
        string EntityTypeKey { get; }
        [CanBeNull]
        string LitigationARBName { get; }
        int? LitigationJudgmentVersion { get; }
        int? LitigationPropertyTableVersion { get; }
        [CanBeNull]
        string SuitProcessingInstructions { get; }
        [CanBeNull]
        string JurisdictionDataloadComment { get; }
        bool IgnoreClientSuitCauseNumber { get; }
        bool IgnoreClientBankruptcyCodes { get; }
        bool Inactive { get; }
        [CanBeNull, ValidationType(typeof(TaxCalcRoundingType)), ValidationFieldLabel("Tax Calculation Rounding Type")]
        DropDownListRequestModelHavingSelectedValueWithKey TaxCalcRoundingType { get; }
        bool TaxCalcCombinePenaltyAndInterest { get; }
        bool TaxCalcRoundMoisFeesSeparately { get; }
        [NotNull]
        IList<SelectedValueWithKey> SelectedBucketPriorities { get; }
        [CanBeNull]
        MultiSelectRequestModelHavingSelectedValuesWithId SummaryReportRecipients { get; }
        [NotNull]
        MultiSelectRequestModelHavingSelectedValuesWithId FilingCounties { get; }
        [CanBeNull]
        MultiSelectRequestModelHavingSelectedValuesWithId DataloadNotificationRecipients { get; }
        [CanBeNull]
        string LitigationClientAcronym { get; set; }
    }
}