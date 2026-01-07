import { AlertType } from '../../../app/interfaces/AlertType';
import { IListOption } from '../../../app/interfaces/IListOption';

import {
    IBasePropertyAccount,
    IBaseTaxRecord
} from '../PropertyAccount/interfaces';
import { IBankruptcyBaseTract } from '../Tract/interfaces';

export interface IMessageType {
    message: string;
    messageType: AlertType;
}

export enum TaxRecordState {
    Changed = 'ChangedInEnterprise', // Green
    Added = 'AddedFromEnterprise', // Yellow
    Removed = 'RemovedFromEnterprise' // Blue  
}

//  "TaxRecordState": "ChangedInEnterprise", <-- color code
export interface ITaxRecord extends IBaseTaxRecord {
    updatedDelequencyDate: Date | string;
    subjurisdiction: IListOption;
    updatedBaseTax: string;
    taxRecordState: TaxRecordState;
}

export interface IPropertyTaxAccount extends IBasePropertyAccount {
    enterpriseAccountNumber: string;
    dataloadDate: Date | string;
    message: IMessageType;
    taxRecord: ITaxRecord[];
}

export interface IBankruptcyTaxItem extends IBankruptcyBaseTract {
    canUpdateTaxes: boolean;
    propertyAccount: IPropertyTaxAccount;
}

export interface ITractTax {
    id: string;
    accountNumber: string;
    description: string;
    canUpdateTaxes: boolean;
    propertyAccounts: IPropertyTaxAccount[];
}

export interface ICaseTax {
    bankruptcyCaseId: string;
    tracts: ITractTax[];
}
