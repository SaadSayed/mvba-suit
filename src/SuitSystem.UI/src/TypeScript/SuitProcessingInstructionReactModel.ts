/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";
import { OfficeReactModel } from "./OfficeReactModel";
import { ReactPhoneModel } from "./ReactPhoneModel";

export interface SuitProcessingInstructionReactModel {
    Jurisdiction: KeyAndDescriptionReactModel;
    CountySeat: string;
    DisplayCountyNumber: string;
    SuitContactOffice: OfficeReactModel;
    SigningAttorney: KeyAndDescriptionReactModel;
    SecondaryAttorney: KeyAndDescriptionReactModel;
    LegalAssistant: KeyAndDescriptionReactModel;
    FilingCounties: KeyAndDescriptionReactModel[];
    JurisdictionInstructions: string;
    CountyInstructions: string;
    MvbaOfficeForSuitLetters: OfficeReactModel;
    MvbaContactForSuitLetters: string;
    ContactPhoneForSuitLetters: ReactPhoneModel;
    NumberOfDaysToPostDateLetters: string;
    TacLetterCopies: boolean;
    LisPendensOnAllCases: boolean;
    TacPetitionCopy: boolean;
    CoverLetterToTac: boolean;
    ServiceOfficer: KeyAndDescriptionReactModel;
    NumberOfCitations: string;
    MvbaProvidesPostageOnCitationsForServiceOutsideTheCounty: boolean;
    MvbaProvidesPostageOnCitationsForCertifiedMailServiceWithinTexas: boolean;
    MvbaProvidesPostageOnCitationsForCertifiedMailServiceOutsideTexas: boolean;
    CtaTaxSchedule: boolean;
    TaxMasterName: string;
    TaxMasterTitle: string;
    SalesOfficer: KeyAndDescriptionReactModel;
    SendIntervenorPetition: boolean;
    County: KeyAndDescriptionReactModel;
}
