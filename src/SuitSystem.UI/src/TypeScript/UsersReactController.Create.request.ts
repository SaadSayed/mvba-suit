/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { RequestPhoneModel } from "./RequestPhoneModel";

export interface Request {
    LoginName: string;
    EFileTexasEmail: string | null;
    OfficeKey: string;
    CourtesyTitleKey: string | null;
    Active: boolean;
    FirstName: string;
    MiddleName: string | null;
    LastName: string;
    NameSuffix: string | null;
    Title: string | null;
    BarNumber: string | null;
    NotaryExpiration: string | null;
    SignatureName: string | null;
    SignatureFontLetter: string | null;
    Phone: RequestPhoneModel | null;
    PreferredName: string | null;
    Initials: string | null;
    Email: string | null;
    EFileTexasPassword: string | null;
    IsLitigationLegalAssistant: boolean;
    IsAdmin: boolean;
    IsAttorney: boolean;
    GenderKey: string | null;
    SignatureEmail: string | null;
    EFileTexasServiceContactGuid: string | null;
    EFileTexasGuid: string | null;
    EFileTexasServiceContactEmail: string | null;
    IsSuitLegalAssistant: boolean;
    CanChangeBankruptcies: boolean;
    CanChangeFilingStatus: boolean;
    CanChangeOtherUserComments: boolean;
    CanSendLastAction: boolean;
    CanChangeLookupData: boolean;
    CanChangeBankruptcyLookupData: boolean;
    CanDeleteFile: boolean;
    CanDeactivateCase: boolean;
    CanChangeTEAData: boolean;
    CanRequestMassMail: boolean;
    CanManageDataloads: boolean;
    CanImportHolds: boolean;
    CanSeeOthersEFilingsInTheMasterList: boolean;
    CanEditAccountTaxes: boolean;
    CanImpersonatePermissions: boolean;
    CanViewLitigation: boolean;
    CanChangeLitigation: boolean;
    DataloadNotificationJurisdictionKeys: string[] | null;
    SummaryReportJurisdictionKeys: string[] | null;
    IsLitigationAttorney: boolean;
}
