using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    public interface IHavePopulateJurisdictionFieldsReact : IAmValidatable
    {
        bool IsTaxCollectionJurisdiction { get; }
        bool IsLitigationJurisdiction { get; }
        [CanBeNull, ValidationReplaceEmptyStringWithNull]
        string LitigationClientName { get; }
        [CanBeNull, ValidationReplaceEmptyStringWithNull]
        string LitigationOfficerName { get; }
        bool SendSummaryReportQuarterly { get; }
        bool IncludeSuitFeesForMassMail { get; }
        [CanBeNull]
        RequestUsAddressModel AlternateReturnAddress { get; }
        [CanBeNull, ValidationType(typeof(ClientSoftwareType)), ValidationReplaceEmptyStringWithNull]
        string ClientSoftwareKey { get; }
        [NotNull, ValidationRequireNonEmpty]
        string ContractLongName { get; }
        [NotNull, ValidationRequireNonEmpty]
        string ContractSortName { get; }
        [NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeKey), ValidationReplaceEmptyStringWithNull]
        string CountyKey { get; }
        [CanBeNull, ValidationReplaceEmptyStringWithNull, ValidationMapsToDomainObjectField(nameof(Jurisdiction.TaxCollectorTitle))]
        string CollectionOfficerTitle { get; }
        [CanBeNull, ValidationType(typeof(CourtesyTitleType)), ValidationReplaceEmptyStringWithNull]
        string CollectionOfficerCourtesyTitleKey { get; }
        [CanBeNull, ValidationReplaceEmptyStringWithNull, ValidationMapsToDomainObjectField(nameof(Jurisdiction.TaxCollectorName))]
        string CollectionOfficerName { get; }
        [CanBeNull, ValidationReplaceEmptyStringWithNull, ValidationMapsToDomainObjectField(nameof(Jurisdiction.TaxCollectorSurname))]
        string CollectionOfficerSurname { get; }
        [CanBeNull, ValidationReplaceEmptyStringWithNull]
        string AppraisalOfficerTitle { get; }
        [CanBeNull, ValidationType(typeof(CourtesyTitleType)), ValidationReplaceEmptyStringWithNull]
        string AppraisalOfficerCourtesyTitleKey { get; }
        [CanBeNull, ValidationReplaceEmptyStringWithNull]
        string AppraisalOfficerName { get; }
        [CanBeNull, ValidationReplaceEmptyStringWithNull]
        string AppraisalOfficerSurname { get; }
        [CanBeNull]
        RequestPhoneModel Phone { get; }
        [CanBeNull, ValidationMapsToDomainObjectField(nameof(Jurisdiction.AlternatePhoneNumber))]
        string AlternatePhone { get; }
        [CanBeNull]
        RequestUsAddressModel AlternateAddress { get; }
        [CanBeNull]
        RequestUsAddressModel BankruptcyReturnAddress { get; }
        [CanBeNull]
        RequestUsAddressModel MailingAddress { get; }
        [CanBeNull, ValidationType(typeof(BaseTaxType)), ValidationReplaceEmptyStringWithNull]
        string BaseTaxTypeKey { get; }
        bool CollectsTitleResearchFee { get; }
        bool CreateTaxSchedule { get; }
        bool GenerateLisPendens { get; }
        [CanBeNull, ValidationReplaceEmptyStringWithNull]
        string MvbaContactPerson { get; }
        [CanBeNull, ValidationReplaceEmptyStringWithNull]
        string PlaintiffLongName { get; }
        [CanBeNull, ValidationType(FieldValidationType.NonNegativeDollarAmount), ValidationReplaceEmptyStringWithNull]
        string TitleResearchFee { get; }
        int DisplayOrderNumber { get; }
        bool SubjurisdictionsArePlaintiffs { get; }
        [CanBeNull, ValidationType(typeof(Office), FieldValidationType.DomainTypeKey), ValidationReplaceEmptyStringWithNull]
        string BranchOfficeKey { get; }
        [CanBeNull, ValidationType(typeof(Office), FieldValidationType.DomainTypeKey), ValidationReplaceEmptyStringWithNull]
        string FieldOfficeKey { get; }
        [CanBeNull, ValidationType(typeof(Office), FieldValidationType.DomainTypeKey), ValidationReplaceEmptyStringWithNull]
        string SuitContactOfficeKey { get; }
        [CanBeNull, ValidationType(typeof(Office), FieldValidationType.DomainTypeKey), ValidationReplaceEmptyStringWithNull]
        string LetterheadOfficeKey { get; }
        [CanBeNull, ValidationType(typeof(Attorney), FieldValidationType.DomainTypeKey), ValidationReplaceEmptyStringWithNull]
        string SigningAttorneyKey { get; }
        [CanBeNull, ValidationType(typeof(Attorney), FieldValidationType.DomainTypeKey), ValidationReplaceEmptyStringWithNull]
        string SecondaryAttorneyKey { get; }
        [CanBeNull, ValidationType(typeof(LegalAssistant), FieldValidationType.DomainTypeKey), ValidationReplaceEmptyStringWithNull]
        string LegalAssistantKey { get; }
        [CanBeNull]
        RequestPhoneModel SuitAlternatePhone { get; }
        [CanBeNull, ValidationType(typeof(PaymentAddressType)), ValidationReplaceEmptyStringWithNull]
        string PaymentAddressTypeKey { get; }
        bool MayNotice { get; }
        bool Client3311 { get; }
        bool TaxLien { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string ContractDate { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string AppraisalLitigationContractDate { get; }
        [NotNull, ValidationType(FieldValidationType.Digits), ValidationReplaceEmptyStringWithNull]
        string NumberOfDaysToPostDateLetters { get; }
        bool TacLetterCopies { get; }
        bool CoverLetterToTac { get; }
        bool SendIntervenorPetition { get; }
        bool TacPetitionCopy { get; }
        [NotNull, ValidationType(typeof(JurisdictionEntityType)), ValidationFieldLabel("Entity Type"), ValidationReplaceEmptyStringWithNull]
        string EntityTypeKey { get; }
        [CanBeNull, ValidationReplaceEmptyStringWithNull]
        string LitigationARBName { get; }
        [CanBeNull, ValidationType(FieldValidationType.Digits), ValidationReplaceEmptyStringWithNull]
        string LitigationJudgmentVersion { get; }
        [CanBeNull, ValidationType(FieldValidationType.Digits), ValidationReplaceEmptyStringWithNull]
        string LitigationPropertyTableVersion { get; }
        [CanBeNull, ValidationReplaceEmptyStringWithNull]
        string SuitProcessingInstructions { get; }
        [CanBeNull, ValidationReplaceEmptyStringWithNull]
        string JurisdictionDataloadComment { get; }
        bool IgnoreClientSuitCauseNumber { get; }
        bool IgnoreClientBankruptcyCodes { get; }
        bool Inactive { get; }
        [CanBeNull, ValidationType(typeof(TaxCalcRoundingType)), ValidationFieldLabel("Tax Calculation Rounding Type"), ValidationReplaceEmptyStringWithNull]
        string TaxCalcRoundingTypeKey { get; }
        bool TaxCalcCombinePenaltyAndInterest { get; }
        bool TaxCalcRoundMoisFeesSeparately { get; }
        [CanBeNull, ValidationType(typeof(User), FieldValidationType.DomainTypeKey)]
        IList<string> SummaryReportRecipientKeys { get; }
        [NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeKey)]
        IList<string> FilingCountyKeys { get; }
        [CanBeNull, ValidationType(typeof(User), FieldValidationType.DomainTypeKey)]
        IList<string> DataloadNotificationRecipientKeys { get; }
        [CanBeNull, ValidationReplaceEmptyStringWithNull]
        string LitigationClientAcronym { get; set; }
    }
}