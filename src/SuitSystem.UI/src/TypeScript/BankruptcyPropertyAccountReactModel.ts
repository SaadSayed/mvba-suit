/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { BankruptcyTaxRecordReactModel } from "./BankruptcyTaxRecordReactModel";
import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";
import { ReactUsAddressModel } from "./ReactUsAddressModel";

export interface BankruptcyPropertyAccountReactModel {
    AccountNumber: string;
    GeoNumber: string;
    Id: string;
    IsActive: boolean;
    ShowMOIS: boolean;
    PropertyDescription: string;
    TaxRecords: BankruptcyTaxRecordReactModel[];
    PropertyType: KeyAndDescriptionReactModel;
    IsTractActive: boolean;
    TractId: string;
    EnterprisePropertyAccountId: string;
    Jurisdiction: KeyAndDescriptionReactModel;
    SitusAddress: ReactUsAddressModel;
}
