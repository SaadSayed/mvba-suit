import { IAddress } from "../../../../app/interfaces/IAddress";
import { IListOption } from "../../../../app/interfaces/IListOption";
import { IPhone } from "../../../../app/interfaces/IPhone";

export interface IWorkOrderEventTotal {
    id: string;
    subjurisdictionKey: string;
    envelopeCount: string;
    letterCount: string;
    propertyCount: string;
    totalBaseTax: string;
    totalCalculatedTax: string;
    enterprisePropertyAccountIds: string[];
}

export interface IMassMailPropertyAccount {
    id: string;
    accountNumber: string;
    geoNumber: string;
    assessedName: string;
}



export interface IWorkOrderEvent {
    id: string;
    currentTaxYear: string;
    calculationYear: string;
    calculationMonth: string;
    correctionNotice: boolean;
    letterTemplate: string;
    propertyTypes: IListOption[];
    returns: IListOption;
    includeInvalidNames: boolean;
    includeBankruptcyAccounts: boolean;
    activeSuits: IListOption; // OptionIncludeExcludeOnly
    judgments: IListOption; // OptionIncludeExcludeOnly
    halfPayInclude: IListOption;
    halfPayType: IListOption;
    quarterPayInclude: IListOption;
    quarterPayType: IListOption;
    insolvent: string;
    canceled: string;
    jurisdictionCode: string;
    paid: string;
    nonDelinquentTaxRecords: boolean;
    notSubjectToAttorneyFees: boolean;
    requireExcludeAccountsSubjurisdictions: IListOption[];
    taxAmountGreaterThan: string | null;
    specificYearSelection: boolean;
    maxAccounts: string | null;
    taxYearFilterType: IListOption | null;
    currentYearRequirement:IListOption;
    priorYearRequirement: IListOption;
    taxYearBegin: string | null;
    taxYearEnd: string | null;
    subjurisdictions: string[];
    holds: string[];
    taxCodeDate: string | null;
    letterDate: string;
    numberOfMonths: string;
    jurisdictionName: string;
    runType: string;
    workOrderNumber: string;
    operator: string;
    transactionDate: string;
    eventTotals: IWorkOrderEventTotal[];
    filterBySubjurisdiction: IListOption;
    taxCodeYear: string;
    jurisdictionLetterDefaultId: string | null;
    returnAddress: IAddress | null;
    letterheadAddress: IAddress | null;
    letterPhone: string;
    letterName: string;
    payName: string;
    paymentInformation: string;
    electronicPayment: string;
    payInPerson: string;
    specialParagraph1: string;
    specialParagraph2: string;
    comments: string | null;
    propertyCount: string;
    letterCount: string;
    totalBaseTax: string;
    totalCalculatedTax: string;
    dataloadEventName: string;
    envelopeCount: string;
    batchKey: string;
    propertyAccounts: IMassMailPropertyAccount[];
    cannotHaveTaxesBefore: string | null;
    cannotHaveTaxesAfter: string | null;
    mostRecentTaxesAfter: string | null;
    realTaxBefore: string | null;
    realTaxAfter: string | null;
    personalTaxBefore: string | null;
    personalTaxAfter: string | null;
    oilTaxBefore: string | null;
    oilTaxAfter: string | null;
    otherTaxBefore: string | null;
    otherTaxAfter: string | null;
    unknownTaxBefore: string | null;
    unknownTaxAfter: string | null;
    mobileHomeTaxBefore: string | null;
    mobileHomeTaxAfter: string | null;
    currentYear: string;
    contactName: string;
    contactType: string;
    contactPhone: string;
    contactFax: string;
    contactEmail: string;
    deadlineDate: string;
    cutoffDate: string;
}
