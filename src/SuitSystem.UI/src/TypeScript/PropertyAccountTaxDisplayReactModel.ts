/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";
import { TaxRecordTaxDisplayReactModel } from "./TaxRecordTaxDisplayReactModel";
import { AlertMessage } from "./AlertMessage";

export interface PropertyAccountTaxDisplayReactModel {
    AccountNumber: string;
    DataLoadDate: string;
    EnterpriseAccountNumber: string;
    Jurisdiction: KeyAndDescriptionReactModel;
    Id: string;
    TaxRecords: TaxRecordTaxDisplayReactModel[];
    Message: AlertMessage;
}
