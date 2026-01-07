/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { RavenUserImpersonationPermission } from "./RavenUserImpersonationPermission";
import { Alert } from "./Alert";

export interface PermissionModel {
    ToChangeBankruptcies: boolean;
    ToChangeFilingStatus: boolean;
    ToEFile: boolean;
    ToChangeLookupData: boolean;
    ToChangeBankruptcyLookupData: boolean;
    ToDeactivateCase: boolean;
    ToChangeOthersComments: boolean;
    ToDeleteUploadedFiles: boolean;
    ToSaveTeaData: boolean;
    ToSeeOthersEFilingsInTheMasterList: boolean;
    ToUploadStampedDocuments: boolean;
    ToChangeBTotalsBuckets: boolean;
    IsAdmin: boolean;
    ToRequestMassMail: boolean;
    ToManageDataloads: boolean;
    ToImportHolds: boolean;
    ToEditAccountTaxes: boolean;
    ToSendLastAction: boolean;
    Actual: RavenUserImpersonationPermission;
    Alert: Alert;
    CanImpersonatePermissions: boolean;
}
