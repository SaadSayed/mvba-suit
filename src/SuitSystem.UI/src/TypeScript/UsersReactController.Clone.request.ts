/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { RequestPhoneModel } from "./RequestPhoneModel";

export interface Request {
    Id: string;
    OriginalLoginName: string;
    Active: boolean;
    OfficeKey: string;
    CourtesyTitleKey: string | null;
    LoginName: string;
    Email: string | null;
    EFileTexasPassword: string | null;
    EFileTexasEmail: string | null;
    SignatureEmail: string | null;
    IsAttorney: boolean;
    IsSuitLegalAssistant: boolean;
    IsLitigationLegalAssistant: boolean;
    CanChangeBankruptcies: boolean;
    CanChangeFilingStatus: boolean;
    CanChangeLookupData: boolean;
    CanChangeBankruptcyLookupData: boolean;
    CanDeleteFile: boolean;
    CanRequestMassMail: boolean;
    CanChangeOtherUserComments: boolean;
    CanSendLastAction: boolean;
    CanManageDataloads: boolean;
    CanImportHolds: boolean;
    CanSeeOthersEFilingsInTheMasterList: boolean;
    CanChangeTEAData: boolean;
    FirstName: string;
    LastName: string;
    MiddleName: string | null;
    NameSuffix: string | null;
    Title: string | null;
    BarNumber: string | null;
    NotaryExpiration: string | null;
    SignatureName: string | null;
    SignatureFontLetter: string | null;
    Phone: RequestPhoneModel | null;
    PreferredName: string | null;
    Initials: string | null;
    IsAdmin: boolean;
    DataloadNotificationJurisdictionKeys: string[] | null;
    GenderKey: string | null;
    EFileTexasServiceContactGuid: string | null;
    EFileTexasGuid: string | null;
    EFileTexasServiceContactEmail: string | null;
    CanDeactivateCase: boolean;
    CanEditAccountTaxes: boolean;
    SummaryReportJurisdictionKeys: string[] | null;
    CanImpersonatePermissions: boolean;
    CanViewLitigation: boolean;
    CanChangeLitigation: boolean;
    IsLitigationAttorney: boolean;
}
