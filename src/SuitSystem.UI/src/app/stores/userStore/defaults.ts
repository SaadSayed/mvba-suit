import { IUserPermission } from './interfaces';
import { ListModel as SettingTypes } from '../../../TypeScript/ListsController.GetSettingTypes.response';
import { ListModel as LocationTypes } from '../../../TypeScript/ListsController.GetSettingLocationTypes.response';
import { ListModel as WorkingSetTypes } from '../../../TypeScript/ListsController.GetWorkingSetTypes.response';
import { Alert } from '../../../TypeScript/Alert';

export const WORKING_SETS_SETTINGS_TYPES: SettingTypes = {
    Values: [
        {
            Identifier: 'mvba',
            DisplayText: 'MVBA'
        },
        {
            Identifier: 'dropdocket',
            DisplayText: 'Drop Docket'
        },
        {
            Identifier: 'intervention',
            DisplayText: 'Intervention'
        }
    ],
    Alert: {
        Text: '',
        Type: ''
    } as Alert
};

export const WORKING_SET_TYPES: WorkingSetTypes = {
    Values: [
        {
            Identifier: 'normal',
            DisplayText: 'Normal'
        },
        {
            Identifier: 'sale',
            DisplayText: 'Sale'
        },
        {
            Identifier: 'setting',
            DisplayText: 'Setting'
        }
    ],
    Alert: {
        Text: '',
        Type: ''
    } as Alert
};

export const WORKING_SETS_LOCATION_TYPES: LocationTypes = {
    Values: [
        {
            Identifier: 'individualcourt',
            DisplayText: 'Individual Court'
        },
        {
            Identifier: 'otherlocation',
            DisplayText: 'Other Location'
        }
    ],
    Alert: {
        Text: '',
        Type: ''
    } as Alert
};

export const DEFAULT_PERMISSIONS: IUserPermission = {
    canChangeBankruptcies: false,
    canChangeFilingStatus: false,
    canChangeLookupData: false,
    canChangeBankruptcyLookupData: false,
    canDeactivateCase: false,
    canChangeOthersComments: false,
    canDeleteUploadedFiles: false,
    canSaveTeaData: false,
    canSeeOthersEFilingsInTheMasterList: false,
    canUploadStampedDocuments: false,
    canChangeBTotalsBuckets: false,
    isAdmin: false,
    canRequestMassMail: false,
    canManageDataloads: false,
    canImportHolds: false,
    canEditAccountTaxes: false,
    canSendLastAction: false,
    canImpersonatePermissions: false,
    canEFile: false
};

export const DEFAULT_MOCK_PERMISSIONS: IUserPermission = {
    canChangeBankruptcies: true,
    canChangeFilingStatus: true,
    canChangeLookupData: true,
    canChangeBankruptcyLookupData: true,
    canDeactivateCase: true,
    canChangeOthersComments: true,
    canDeleteUploadedFiles: true,
    canSaveTeaData: true,
    canSeeOthersEFilingsInTheMasterList: true,
    canUploadStampedDocuments: true,
    canChangeBTotalsBuckets: true,
    isAdmin: true,
    canRequestMassMail: true,
    canManageDataloads: true,
    canImportHolds: true,
    canEditAccountTaxes: true,
    canSendLastAction: true,
    canImpersonatePermissions: true,
    canEFile: true
};
