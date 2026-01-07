import { IAddress } from '../../../../app/interfaces/IAddress';
import { IContact } from '../../../../app/interfaces/IContact';
import { IPhone } from '../../../../app/interfaces/IPhone';
import {
    OptionIncludeExcludeOnly,
    OptionMustMustNotMay,
    OptionNoneRequireExclude
} from '../../../../app/interfaces/options';
import { IAccountsAndTaxRecords } from '../../LetterTemplates/LetterTemplate/Forms/Filters/AccountsAndTaxRecords/interfaces';
import { IHolds } from '../../LetterTemplates/LetterTemplate/Forms/Filters/Holds/interfaces';
import { IPropertyTypeYearSelection } from '../../LetterTemplates/LetterTemplate/Forms/Filters/PropertyTypeYearSelection/interfaces';
import { IPropertyTypes } from '../../LetterTemplates/LetterTemplate/Forms/Filters/PropertyTypes/interface';
import { IBankruptcyAndSuitStatus } from '../../LetterTemplates/LetterTemplate/Forms/Filters/Status/interfaces';
import { ITaxYearSelection, TaxYearType } from '../../LetterTemplates/LetterTemplate/Forms/Filters/TaxYear/interface';
import { IWorkOrderListItem } from '../List/interfaces';
import * as yup from 'yup';
import { workOrderTemplateValidation } from './validation';
import { IListOption } from '../../../../app/interfaces/IListOption';

export interface IBaseWorkOrder {
    countyName: string;
    collectorName: string;
    branchOffice: IListOption;
    fieldOffice: IListOption;
    signingAttorney: IListOption
    legalAssistant: IListOption;
    jurisdictionCode: string;

    // Mass Mail Contact
    massMailContact: IContact;

    correctionNotice: boolean;
    calculationMonth: string;
    calculationYear: string;
    numberOfMonths: string;
    letterDate: Date | null;
    cutoffDate: Date | null;
    dateMailed: Date | null;

    // Jurisdiction Details
    returnAddress: IAddress;
    letterheadAddress: IAddress;
    letterPhone: string;
    specialInstructions: string; // TOOD update this to intructions array.

    returns: IListOption; // OptionIncludeExcludeOnly;
    includeInvalidNames: boolean;
    filterBySubjurisdiction: IListOption; // OptionNoneRequireExclude;
    subjurisdictions: IListOption[];
    requireExcludeAccountsSubjurisdictions: IListOption[];

    // Payment Information
    letterName: string; //on WorkOrderListItem
    payName: string;
    paymentInformation: string;
    electronicPayment: string;
    inPersonPayment: string;
    specialParagraph1: string;
    specialParagraph2: string;

    // Spanish Payment Information
    letterNameSpanish: string,
    paymentInformationSpanish: string,
    electronicPaymentSpanish: string,
    payInPersonSpanish: string,
    specialParagraph1Spanish: string,
    specialParagraph2Spanish: string,

    includeSpanish: boolean;

    currentTaxYear: string;
    minimumTaxAmount: string;
    letterCode: string;
}

export interface IWorkOrderEventListItem  {
    id: string;
    propertyCount: string;
    letterCount: string;
    runType: string;
    transactionDate: Date;
    totalBaseTax: string;
    totalCalculatedTax: string;
    envelopeCount: string;
    dataloadEventName: string;
}

export interface IWorkOrderSpecificTaxYearSelection {
    taxYearFilterType: IListOption;
    taxYearBegin: string;
    taxYearEnd: string;

    specificYearSelection: boolean;
    priorYearRequirement: IListOption;
    currentYearRequirement: IListOption;

    cannotHaveTaxesBefore: string;
    cannotHaveTaxesAfter: string;
    mostRecentTaxesAfter: string;

    taxCodeYear: string | null;
    taxCodeDate: Date | null;
    deadlineDate: Date | null;
}

export interface IWorkOrder
    extends Omit<IWorkOrderListItem, 'status' | 'calculateDeadlineDate'>,
        IWorkOrderSpecificTaxYearSelection,
        IPropertyTypeYearSelection,
        IPropertyTypes,
        IBankruptcyAndSuitStatus,
        IAccountsAndTaxRecords,
        IHolds,
        IBaseWorkOrder {
            eventList: IWorkOrderEventListItem[]
}

export type IWorkOrderData = yup.Asserts<typeof workOrderTemplateValidation>;
export type IWorkOrderFormNames = keyof IWorkOrderData;
