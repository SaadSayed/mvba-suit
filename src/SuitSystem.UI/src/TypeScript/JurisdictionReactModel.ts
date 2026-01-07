/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { JurisdictionBTotalsBucketPriorityReactModel } from "./JurisdictionBTotalsBucketPriorityReactModel";
import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";
import { ReactUsAddressModel } from "./ReactUsAddressModel";
import { ReactPhoneModel } from "./ReactPhoneModel";

export interface JurisdictionReactModel {
    Id: string;
    ContractSortName: string;
    JurisdictionCode: string;
    BTotalsBucketPriorities: JurisdictionBTotalsBucketPriorityReactModel[];
    SummaryReportRecipients: KeyAndDescriptionReactModel[];
    DataloadNotificationRecipients: KeyAndDescriptionReactModel[];
    SendSummaryReportQuarterly: boolean;
    IncludeSuitFeesForMassMail: boolean;
    AlternateReturnAddress: ReactUsAddressModel;
    ClientSoftware: KeyAndDescriptionReactModel;
    Key: string;
    ContractLongName: string;
    County: KeyAndDescriptionReactModel;
    CollectionOfficerTitle: string;
    CollectionOfficerCourtesyTitle: KeyAndDescriptionReactModel;
    CollectionOfficerName: string;
    CollectionOfficerSurname: string;
    Inactive: boolean;
    Phone: ReactPhoneModel;
    AlternateAddress: ReactUsAddressModel;
    MailingAddress: ReactUsAddressModel;
    BaseTaxType: KeyAndDescriptionReactModel;
    CollectsTitleResearchFee: boolean;
    CreateTaxSchedule: boolean;
    GenerateLisPendens: boolean;
    MvbaContactPerson: string;
    PlaintiffLongName: string;
    TitleResearchFee: string;
    DisplayOrderNumber: number;
    SubjurisdictionsArePlaintiffs: boolean;
    BranchOffice: KeyAndDescriptionReactModel;
    FieldOffice: KeyAndDescriptionReactModel;
    LetterheadOffice: KeyAndDescriptionReactModel;
    SuitContactOffice: KeyAndDescriptionReactModel;
    SigningAttorney: KeyAndDescriptionReactModel;
    SecondaryAttorney: KeyAndDescriptionReactModel;
    LegalAssistant: KeyAndDescriptionReactModel;
    AlternatePhone: string;
    PaymentAddressType: KeyAndDescriptionReactModel;
    TaxCalcRoundingType: KeyAndDescriptionReactModel;
    TaxCalcCombinePenaltyAndInterest: boolean;
    TaxCalcRoundMoisFeesSeparately: boolean;
    MayNotice: boolean;
    Client3311: boolean;
    TaxLien: boolean;
    ContractDate: string;
    Subjurisdictions: KeyAndDescriptionReactModel[];
    FilingCounties: KeyAndDescriptionReactModel[];
    NumberOfDaysToPostDateLetters: string;
    TacLetterCopies: boolean;
    CoverLetterToTac: boolean;
    SendIntervenorPetition: boolean;
    SuitProcessingInstructions: string;
    TacPetitionCopy: boolean;
    IgnoreClientSuitCauseNumber: boolean;
    IgnoreClientBankruptcyCodes: boolean;
    SuitAlternatePhone: ReactPhoneModel;
    IsTaxCollectionJurisdiction: boolean;
    IsLitigationJurisdiction: boolean;
    LitigationClientName: string;
    AppraisalOfficerTitle: string;
    AppraisalOfficerCourtesyTitle: KeyAndDescriptionReactModel;
    AppraisalOfficerName: string;
    AppraisalOfficerSurname: string;
    AppraisalLitigationContractDate: string;
    EntityType: KeyAndDescriptionReactModel;
    LitigationOfficerName: string;
    LitigationARBName: string;
    LitigationJudgmentVersion: string;
    LitigationPropertyTableVersion: string;
    LitigationClientAcronym: string;
    BankruptcyReturnAddress: ReactUsAddressModel;
    JurisdictionDataloadComment: string;
}
