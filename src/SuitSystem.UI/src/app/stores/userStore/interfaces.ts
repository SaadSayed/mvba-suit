import { IListOption } from "../../interfaces/IListOption";

export enum PermissionTypes {
    IsAdmin = "IsAdmin",
    CanChangeBankruptcies = "CanChangeBankruptcies",
    CanChangeBTotalsBuckets = "CanChangeBTotalsBuckets",
    CanChangeFilingStatus = "CanChangeFilingStatus",
    CanChangeLitigation = "CanChangeLitigation",
    CanChangeLookupData = "CanChangeLookupData",
    CanChangeBankruptcyLookupData = "CanChangeBankruptcyLookupData",
    CanChangeOthersComments = "CanChangeOthersComments",
    CanDeactivateCase = "CanDeactivateCase",
    CanDeleteUploadedFiles = "CanDeleteUploadedFiles",
    CanEFile = "CanEFile",
    CanEditAccountTaxes = "CanEditAccountTaxes",
    CanImportHolds = "CanImportHolds",
    CanManageDataloads = "CanManageDataloads",
    CanRequestMassMail = "CanRequestMassMail",
    CanSaveTeaData = "CanSaveTeaData",
    CanSeeOthersEFilingsInTheMasterList = "CanSeeOthersEFilingsInTheMasterList",
    CanSendLastAction = "CanSendLastAction",
    CanUploadStampedDocuments = "CanUploadStampedDocuments",
    CanImpersonatePermissions = "CanImpersonatePermissions",
    CanViewLitigation = "CanViewLitigation",
}

export enum EffectivePermissionTypes { 
    IsAdmin = "IsAdmin",
    ToChangeBankruptcies = "ToChangeBankruptcies",
    ToChangeBTotalsBuckets = "ToChangeBTotalsBuckets",
    ToChangeFilingStatus = "ToChangeFilingStatus",
    ToChangeLitigation = "ToChangeLitigation",
    ToChangeLookupData = "ToChangeLookupData",
    ToChangeBankruptcyLookupData = "ToChangeBankruptcyLookupData",
    ToChangeOthersComments = "ToChangeOthersComments",
    ToDeactivateCase = "ToDeactivateCase",
    ToDeleteUploadedFiles = "ToDeleteUploadedFiles",
    ToEFile = " ToEFile",
    ToEditAccountTaxes = "ToEditAccountTaxes",
    ToImportHolds = "ToImportHolds",
    ToManageDataloads = "ToManageDataloads",
    ToRequestMassMail = "ToRequestMassMail",
    ToSaveTeaData = "ToSaveTeaData",
    ToSeeOthersEFilingsInTheMasterList = "ToSeeOthersEFilingsInTheMasterList",
    ToSendLastAction = "ToSendLastAction",
    ToUploadStampedDocuments = "ToUploadStampedDocuments",
    CanImpersonatePermissions = "CanImpersonatePermissions",
    ToViewLitigation = "ToViewLitigation",
}

export type UserPermissionType =
    'canChangeBankruptcies' |
    'canChangeFilingStatus' |
    'canChangeLookupData' |
    'canChangeBankruptcyLookupData' |
    'canDeactivateCase' |
    'canChangeOthersComments' |
    'canDeleteUploadedFiles' |
    'canSaveTeaData' |
    'canSeeOthersEFilingsInTheMasterList' |
    'canUploadStampedDocuments' |
    'canChangeBTotalsBuckets' |
    'isAdmin' |
    'canRequestMassMail' |
    'canManageDataloads' |
    'canImportHolds' |
    'canEditAccountTaxes' |
    'canSendLastAction' |
    'canImpersonatePermissions' |
    'canEFile';

export interface IUserPermission {
    canChangeBankruptcies: boolean;
    canChangeFilingStatus: boolean;
    canChangeLookupData: boolean;
    canChangeBankruptcyLookupData: boolean;
    canDeactivateCase: boolean;
    canChangeOthersComments: boolean;
    canDeleteUploadedFiles: boolean;
    canSaveTeaData: boolean;
    canSeeOthersEFilingsInTheMasterList: boolean;
    canUploadStampedDocuments: boolean;
    canChangeBTotalsBuckets: boolean;
    isAdmin: boolean;
    canRequestMassMail: boolean;
    canManageDataloads: boolean;
    canImportHolds: boolean;
    canEditAccountTaxes: boolean;
    canSendLastAction: boolean;
    canImpersonatePermissions: boolean;
    canEFile: boolean;
}

export interface IMockPermissions {
    canChangeBankruptcies?: boolean;
    canChangeFilingStatus?: boolean;
    canChangeLookupData?: boolean;
    canChangeBankruptcyLookupData?: boolean;
    canDeactivateCase?: boolean;
    canChangeOthersComments?: boolean;
    canDeleteUploadedFiles?: boolean;
    canSaveTeaData?: boolean;
    canSeeOthersEFilingsInTheMasterList?: boolean;
    canUploadStampedDocuments?: boolean;
    canChangeBTotalsBuckets?: boolean;
    isAdmin?: boolean;
    canRequestMassMail?: boolean;
    canManageDataloads?: boolean;
    canImportHolds?: boolean;
    canEditAccountTaxes?: boolean;
    canSendLastAction?: boolean;
    canImpersonatePermissions?: boolean;
    canEFile?: boolean;
}

export interface IUserSettings {
    loginName: string;
    userDisplayName: string;
    userId: string;
    defaultWorkingSet: IListOption;
    defaultBatch: IListOption;
    lastUpdated: Date;  
}