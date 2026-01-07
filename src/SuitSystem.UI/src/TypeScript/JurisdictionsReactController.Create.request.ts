/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { RequestUsAddressModel } from "./RequestUsAddressModel";
import { RequestPhoneModel } from "./RequestPhoneModel";

export interface Request {
    ContractSortName: string;
    JurisdictionCode: string;
    SelectedBucketPriorityKeys: string[];
    SummaryReportRecipientKeys: string[] | null;
    DataloadNotificationRecipientKeys: string[] | null;
    SendSummaryReportQuarterly: boolean;
    IncludeSuitFeesForMassMail: boolean;
    AlternateReturnAddress: RequestUsAddressModel | null;
    ClientSoftwareKey: string | null;
    ContractLongName: string;
    CountyKey: string;
    CollectionOfficerTitle: string | null;
    CollectionOfficerCourtesyTitleKey: string | null;
    CollectionOfficerName: string | null;
    CollectionOfficerSurname: string | null;
    Inactive: boolean;
    Phone: RequestPhoneModel | null;
    AlternateAddress: RequestUsAddressModel | null;
    BankruptcyReturnAddress: RequestUsAddressModel | null;
    MailingAddress: RequestUsAddressModel | null;
    BaseTaxTypeKey: string | null;
    CollectsTitleResearchFee: boolean;
    CreateTaxSchedule: boolean;
    GenerateLisPendens: boolean;
    MvbaContactPerson: string | null;
    PlaintiffLongName: string | null;
    TitleResearchFee: string | null;
    DisplayOrderNumber: number;
    SubjurisdictionsArePlaintiffs: boolean;
    BranchOfficeKey: string | null;
    FieldOfficeKey: string | null;
    LetterheadOfficeKey: string | null;
    SuitContactOfficeKey: string | null;
    SigningAttorneyKey: string | null;
    SecondaryAttorneyKey: string | null;
    LegalAssistantKey: string | null;
    AlternatePhone: string | null;
    PaymentAddressTypeKey: string | null;
    TaxCalcRoundingTypeKey: string | null;
    TaxCalcCombinePenaltyAndInterest: boolean;
    TaxCalcRoundMoisFeesSeparately: boolean;
    MayNotice: boolean;
    Client3311: boolean;
    TaxLien: boolean;
    ContractDate: string | null;
    FilingCountyKeys: string[];
    NumberOfDaysToPostDateLetters: string;
    TacLetterCopies: boolean;
    CoverLetterToTac: boolean;
    SendIntervenorPetition: boolean;
    SuitProcessingInstructions: string | null;
    TacPetitionCopy: boolean;
    JurisdictionDataloadComment: string | null;
    IgnoreClientSuitCauseNumber: boolean;
    IgnoreClientBankruptcyCodes: boolean;
    SuitAlternatePhone: RequestPhoneModel | null;
    IsTaxCollectionJurisdiction: boolean;
    IsLitigationJurisdiction: boolean;
    LitigationClientName: string | null;
    LitigationClientAcronym: string | null;
    AppraisalOfficerTitle: string | null;
    AppraisalOfficerCourtesyTitleKey: string | null;
    AppraisalOfficerName: string | null;
    AppraisalOfficerSurname: string | null;
    AppraisalLitigationContractDate: string | null;
    EntityTypeKey: string;
    LitigationOfficerName: string | null;
    LitigationARBName: string | null;
    LitigationJudgmentVersion: string | null;
    LitigationPropertyTableVersion: string | null;
}
