/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { RequestUsAddressModel } from "./RequestUsAddressModel";

export interface Request {
    BankruptcyCaseId: string;
    AccountNumber: string;
    PropertyTypeKey: string;
    AssessedName: string | null;
    PropertyDescription: string | null;
    SitusAddress: RequestUsAddressModel | null;
    EnterprisePropertyAccountId: string | null;
}
