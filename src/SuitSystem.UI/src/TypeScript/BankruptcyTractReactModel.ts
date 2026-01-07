/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { ReactUsAddressModel } from "./ReactUsAddressModel";
import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";

export interface BankruptcyTractReactModel {
    Id: string;
    BankruptcyCaseId: string;
    AccountNumber: string;
    AssessedName: string;
    PropertyDescription: string;
    SitusAddress: ReactUsAddressModel;
    IsActive: boolean;
    DisplayOrderNumber: string;
    PropertyType: KeyAndDescriptionReactModel;
    PropertyAccounts: string[];
    BankruptcyClaims: string[];
    BaseTax: string;
    TotalTax: string;
    DateOfLastClaim: string;
    YearsDue: string;
    Jurisdictions: KeyAndDescriptionReactModel[];
    HasClaims: boolean;
}
