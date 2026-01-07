/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";
import { ReactUsAddressModel } from "./ReactUsAddressModel";
import { ReactPhoneModel } from "./ReactPhoneModel";

export interface UserReactModel {
    Active: boolean;
    Office: KeyAndDescriptionReactModel;
    CourtesyTitle: KeyAndDescriptionReactModel;
    Address: ReactUsAddressModel;
    Id: string;
    LoginName: string;
    Email: string;
    EFileTexasPassword: string;
    EFileTexasEmail: string;
    SignatureEmail: string;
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
    Key: string;
    HasImage: boolean;
    ImagePath: string;
    FirstName: string;
    LastName: string;
    MiddleName: string;
    NameSuffix: string;
    Title: string;
    BarNumber: string;
    NotaryExpiration: string;
    SignatureName: string;
    SignatureFontLetter: string;
    Phone: ReactPhoneModel;
    PreferredName: string;
    Initials: string;
    Name: string;
    IsAdmin: boolean;
    DataloadNotificationJurisdictions: KeyAndDescriptionReactModel[];
    Alias: KeyAndDescriptionReactModel;
    Gender: KeyAndDescriptionReactModel;
    EFileTexasServiceContactGuid: string;
    EFileTexasGuid: KeyAndDescriptionReactModel;
    EFileTexasServiceContactEmail: string;
    CanDeactivateCase: boolean;
    CanEditAccountTaxes: boolean;
    SummaryReportJurisdictions: KeyAndDescriptionReactModel[];
    CanImpersonatePermissions: boolean;
    OriginalLoginName: string;
    IsLitigationAttorney: boolean;
    AttorneyId: string;
    CanChangeBTotalsBuckets: boolean;
}
