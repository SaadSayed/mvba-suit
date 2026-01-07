import { IAddress } from "../../../app/interfaces/IAddress";
import * as yup from 'yup';
import { validationSchema } from "./Edit/forms/validation";
import { IListOption } from "../../../app/interfaces/IListOption";

export interface IBaseTaxRecord {
    id: string;
    baseTax: string;
    delinquencyDate: Date | string;
    taxYear: string;
}

export interface IBankruptcyTaxRecord extends IBaseTaxRecord {
    subjurisdiction: IListOption;
    maintenanceOperationsTax: string;
    interestSinkingTax: string;
    feeDue: string;
    interestDue: string;
    penaltyDue: string;
    totalDue: string;
    isSubTotal: boolean;
    isTotal: boolean;
    totalDescription: string;
    isEstimate:     boolean;
}

export interface IBasePropertyAccount {
    id: string;
    jurisdiction: IListOption;
    accountNumber: string;
}

export interface IBankruptcyPropertyAccount  extends IBasePropertyAccount {
    geoNumber: string;
    isActive: boolean;
    showMOIS: boolean;
    tractId: string;
    propertyDescription: string;
    enterprisePropertyAccountId: string;
    propertyType: IListOption;
    isTractActive: boolean;
    situsAddress: IAddress;
    taxRecords: IBankruptcyTaxRecord[];
}

export type IBankruptcyPropertyAccountFormData =  yup.Asserts<typeof validationSchema>
export type IBankruptcyPropertyAccountFormNames = keyof IBankruptcyPropertyAccountFormData;  // TODO:


export interface ITaxRecordFormData {
    BaseTax: string;
    IsEstimate: boolean;
    DelinquencyDate?: Date | string;
    Id: string;
}
export interface IBankruptcyPropertyAccountWithTaxTableFormData extends IBankruptcyPropertyAccountFormData {
    TaxRecords: ITaxRecordFormData[];
}