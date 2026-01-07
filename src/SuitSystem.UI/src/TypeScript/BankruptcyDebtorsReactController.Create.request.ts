/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { RequestUsAddressModel } from "./RequestUsAddressModel";

export interface Request {
    BankruptcyCaseId: string;
    Name: string;
    Ssn: string | null;
    CorporateTaxId: string | null;
    AKAs: string[] | null;
    FKAs: string[] | null;
    IsProSe: boolean;
    Address: RequestUsAddressModel | null;
    LinkedAttorneys: string[] | null;
}
