import Debug from 'debug';
import { makeAutoObservable, toJS } from 'mobx';
import { Request } from '../../../TypeScript/BatchesController.Create.request';
import { ListItem } from '../../../TypeScript/ListItem';
import { StringListModel as ActualPermissions } from '../../../TypeScript/ListsController.GetCurrentUserActualPermissions.response';
import { ListModel as Batches } from '../../../TypeScript/ListsController.GetCurrentUserBatches.response';
import { StringListModel as EffectivePermissions } from '../../../TypeScript/ListsController.GetCurrentUserEffectivePermissions.response';
import { ListModel as WorkingSets } from '../../../TypeScript/ListsController.GetCurrentUserWorkingSets.response';
import { WorkingSetSavedResult } from '../../../TypeScript/WorkingSetsController.CreateNormalWorkingSet.response';
import { convertListItemToListOption } from '../../../components/Form/utils';
import userAPI from '../../api/user';
import { ICreateWorkingSetData } from '../../api/user/createWorkingSet';
import { IListOption } from '../../interfaces/IListOption';
import { userPermissionStorage, userSettingsStorage } from '../storage/storage';
import {
    DEFAULT_MOCK_PERMISSIONS,
    DEFAULT_PERMISSIONS,
    WORKING_SETS_LOCATION_TYPES,
    WORKING_SETS_SETTINGS_TYPES,
    WORKING_SET_TYPES
} from './defaults';
import {
    EffectivePermissionTypes,
    IMockPermissions,
    IUserPermission,
    IUserSettings,
    UserPermissionType
} from './interfaces';
import {
    isUserPermissionType,
    setActualPermissions,
    setEffectivePermissions
} from './setPermissions';
import { differenceInHours } from 'date-fns';
const log = Debug('app:stores:userStore');
const mode = import.meta.env.MODE;
/**
 * effectiveUserPermissions are the effective permissions for the current user.
 * Admin and other 'specific' users will have a 'canImpersonatePermissions' propety that allows that user
 * to impersonate other user permissions.
 *
 * Form most users the actual permissions will be the same as the effective permissions.
 */
export default class UserStore {
    userSettings: IUserSettings = {
        userId: '',
        userDisplayName: '',  
        loginName: '',
        defaultBatch: { value: '', label: '' },
        defaultWorkingSet: { value: '', label: '' },
        lastUpdated: new Date(2000, 0, 1) // <-- set to a date in the past so that the userSettings will be updated on first load.
    };
    userSettingsLoading = false;

    effectiveUserPermissions: IUserPermission = userPermissionStorage.get()|| DEFAULT_PERMISSIONS;
    actualUserPermissions: IUserPermission = DEFAULT_PERMISSIONS;
    permissionsLoading = true;

    userBatches: Omit<Batches, 'Alert'> = {
        Values: []
    };
    userBatchesLoading = false;

    userWorkingSets: Omit<WorkingSets, 'Alert'> = {
        Values: []
    };
    userWorkingSetsLoading = false;

    workingSetsSettingTypes =  WORKING_SETS_SETTINGS_TYPES;
    workingSetsSettingLocationTypes = WORKING_SETS_LOCATION_TYPES;
    workingSetTypes = WORKING_SET_TYPES;
    isStoreSetup = false;  

    constructor() {
        makeAutoObservable(this);
    }

    get effectivePermissions() {
        return toJS(this.effectiveUserPermissions);
    }

    get actualPermissions() {
        return toJS(this.actualUserPermissions);
    }

    get defaultBatchId() {
        return toJS(this.userSettings?.defaultBatch.value);
    }

    get defaultWorkingSetId() {
        return toJS(this.userSettings?.defaultWorkingSet.value);
    }

    get workingSetTypesList() {
        return toJS(convertListItemToListOption(this.workingSetTypes.Values));
    }

    get workingSetSettingTypeList(): IListOption[] {
        return toJS(
            convertListItemToListOption(this.workingSetsSettingTypes.Values)
        );
    }

    get workingSetSettingLocationTypeList(): IListOption[] {
        return toJS(
            convertListItemToListOption(
                this.workingSetsSettingLocationTypes.Values
            )
        );
    }

    get orderedBatchList() {
        log('this.userBatches: ', this.userBatches);
        if (
            !this.userBatches.hasOwnProperty('Values') ||
            this.userBatches?.Values.length === 0
        ) {
            return [];
        }

        if (this.userSettings?.defaultBatch?.value && this.userBatches) {
            // Move the default batch to the top of the list
            const defaultId = this.userSettings.defaultBatch.value;
            const defaultBatch = this.userBatches.Values.filter(
                (item: ListItem) => item.Identifier === defaultId
            );
            const otherBatches = this.userBatches.Values.filter(
                (item: ListItem) => item.Identifier !== defaultId
            );
            return toJS(defaultBatch.concat(otherBatches));
        } else {
            return toJS(this.userBatches?.Values);
        }
    }

    get orderedWorkingSetsList() {
        if (this.userSettings?.defaultWorkingSet?.value && this.userWorkingSets) {
            // Move the default Working Set to the top of the list
            const defaultId = this.userSettings.defaultWorkingSet.value;
            const defaultWorkingSet = this.userWorkingSets.Values.filter(
                (item: ListItem) => item.Identifier === defaultId
            );
            const otherWorkingSets = this.userWorkingSets.Values.filter(
                (item: ListItem) => item.Identifier !== defaultId
            );
            return toJS(defaultWorkingSet.concat(otherWorkingSets));
        } else {
            return toJS(this.userWorkingSets?.Values);
        }
    }

    setupUserStore = async () => {
        if (this.isStoreSetup) return;
        log("setupUserStore");
        if (mode === 'storybook') {
            userPermissionStorage.remove();
            this.mockPermissions(DEFAULT_MOCK_PERMISSIONS);
        } else {
            this.loadUserPermissions();
        }
   
        this.getUserSettings();
        this.getUserBatches();
        this.getUserSettings();
        this.getUserWorkingSets();
        this.isStoreSetup = true;
    };

    /**
     * Storybook tests will not have access to the API.
     * Tests will need to mock the permissions.
     * @returns 
     */
    loadUserPermissions = async () => {
        log('loadUserPermissions');

        this.setPermissionsLoadingState(true);
        try {
            const actualPermissions =
                await userAPI.getCurrentUserActualPermissions();
            const effectivePermissions =
                await userAPI.getCurrentUserEffectivePermissions();
            log('actualPermissions: ', actualPermissions);
            log('effectivePermissions: ', effectivePermissions);
            if (
                actualPermissions === undefined ||
                effectivePermissions === undefined
            ) {
                this.setPermissionsLoadingState(false);
                throw new Error('Permissions are undefined');
            } else {
                this.setEffectiveUserPermissions(effectivePermissions);
                this.setActualUserPermissions(actualPermissions);
            }
            this.setPermissionsLoadingState(false);
        } catch (error) {
            log(error);
        }
    };

    getUserSettings = async () => {
        const userSettings = userSettingsStorage.get();
        if (
            userSettings &&
            differenceInHours(new Date(), userSettings.lastUpdated) < 24
        ) {
            log('userSettings from LocalStorage: ', userSettings);
            this.setUserSettings(userSettings);
        } else {
            try {
                this.userSettingsLoading = true;
                const settings = await userAPI.getCurrentUserSettings();
                if (!settings) {
                    this.setUserLoadingState(false);
                    log("User settings are undefined. Using Default", toJS(this.userSettings));
                    throw new Error('User settings are undefined');

                } else {
                    log('userSettings from API: ', settings);
                    this.setUserSettings(settings);
                    this.setUserLoadingState(false);
                }
           
            } catch (error) {
                log(error);
                this.setUserLoadingState(false);
            }
        }
    };

    getUserBatches = async () => {
        try {
            this.userBatchesLoading = true;
            await this.getUserSettings(); // <-- just in case the user settings are not set.
            const batches = await userAPI.getCurrentUserBatches();
            this.setUserBatches(batches);
            this.userBatchesLoading = false;
        } catch (error) {
            log(error);
            this.userBatchesLoading = false;
        }
    };

    createNewBatch = async (data: Request) => {
        this.userBatchesLoading = true;
        try {
            const response = await userAPI.createBatch(data);
            const newBatch: ListItem = {
                Identifier: `${response.Id}`,
                DisplayText: data.Name
            };
            if (data.IsDefault) {
                this.updateDefaultBatchId(newBatch.Identifier);
            }
            this.addNewBatchToBatches(newBatch);
            this.setCurrentActiveBatch(newBatch.Identifier);

            this.userBatchesLoading = false;
        } catch (error) {
            log(error);
            this.userBatchesLoading = false;
        }
    };

    setCurrentActiveBatch = async (batchId: string) => {
        log('setCurrentActiveBatch:batchId: ', batchId);
        try {
            await userAPI.setActiveBatch({
                DefaultBatchId: batchId
            });
            this.updateDefaultBatchId(batchId);
        } catch (error) {
            log(error);
        }
    };

    getUserWorkingSets = async () => {
        try {
            this.userWorkingSetsLoading = true;
            await this.getUserSettings(); // <-- just in case the user settings are not set.
            const workingSets = await userAPI.getCurrentUserWorkingSets();
            this.setUserWorkingSets(workingSets);
            this.userWorkingSetsLoading = false;
        } catch (error) {
            log(error);
            this.userWorkingSetsLoading = false;
        }
    };

    setCurrentActiveWorkingSet = async (workingSetId: string) => {
        // TODO: We need to get an updated user object which the new default Working Set Id.
        log('setCurrentActiveWorkingSet:workingSetId: ', workingSetId);
        try {
            await userAPI.setActiveWorkingSet({
                DefaultWorkingSetId: workingSetId
            });
            this.updateDefaultWorkingSetId(workingSetId);
        } catch (error) {
            log(error);
        }
    };

    createNewWorkingSet = async (data: ICreateWorkingSetData) => {
        this.userWorkingSetsLoading = true;
        try {
            const response: WorkingSetSavedResult =
                await userAPI.createWorkingSet(data);
            this.addNewWorkingSetToWorkingSets(response);
            this.setCurrentActiveWorkingSet(response.Identifier);
            this.userWorkingSetsLoading = false;
        } catch (error) {
            log(error);
            this.userWorkingSetsLoading = false;
        }
    };

    resetUserPermissions = async () => {
        if (this.actualUserPermissions === undefined) return;

        this.effectiveUserPermissions = { ...this.actualUserPermissions };
        userPermissionStorage.set(this.actualUserPermissions);
        log('resetUserPermissions ', toJS(this.actualUserPermissions));
        log('EffectiveUserPermissions ', toJS(this.effectiveUserPermissions));
        try {
            // TODO this API call doesn't need to return anything.
            await userAPI.resetUserImpersonatedPermissions();
        } catch (error) {
            log(error);
        }
    };

    removeUserPermissions = async () => {
        // canImpersonatePermisssions should always be true if the user is allowed to call this method.
        this.effectiveUserPermissions = {
            ...DEFAULT_PERMISSIONS,
            ...{ canImpersonatePermissions: true }
        };
        try {
            await userAPI.removeUserPermissions();
        } catch (error) {
            log(error);
        }
    };

    changeUserPermissions = async (permission: EffectivePermissionTypes) => {
        const data = {
            PermissionName: permission
        };
        // Remove 'To' and replace with 'can' to match the API request with IUserPermission property names..
        const userPermission = 'can'.concat(
            permission.substring(2, permission.length)
        );
        log('userPermission: ', userPermission);
        this.changeUserPermission(userPermission);

        try {
            await userAPI.changeUserImpersonatedPermissions(data);
        } catch (error) {
            log(error);
        }
    };

    /**
     * Used for testing purposes only.
     * @param permission
     */
    mockPermissions = (permission: IMockPermissions) => {
        const mockPermission = (this.effectiveUserPermissions = {
            ...this.effectiveUserPermissions,
            ...permission
        });
        this.permissionsLoading = false;
        userPermissionStorage.set(mockPermission);
        this.effectiveUserPermissions = mockPermission;
        this.actualUserPermissions = mockPermission;
};

    private changeUserPermission = (permission: string) => {
        log(
            'changeUserPermission permissionType ',
            isUserPermissionType(permission)
        );
        if (isUserPermissionType(permission)) {
            log('isPermissionType');
            this.effectiveUserPermissions[permission] =
                !this.effectiveUserPermissions[permission];

            const localStoragePermissions = userPermissionStorage.get();
            if (localStoragePermissions) {
                localStoragePermissions[permission] =
                    this.effectiveUserPermissions[permission];
                userPermissionStorage.set(localStoragePermissions);
            }
            log('userPermission: ', this.effectiveUserPermissions);
        }
    };

    private setUserSettings = (settings: IUserSettings) => {
        userSettingsStorage.set(settings);
        this.userSettings = settings;
    };

    private updateDefaultBatchId = (batchId: string) => {
        this.userSettings.defaultBatch.value = batchId;
        userSettingsStorage.set(this.userSettings);
    };

    private updateDefaultWorkingSetId = (workingSetId: string) => {
        this.userSettings.defaultWorkingSet.value = workingSetId;
        userSettingsStorage.set(this.userSettings);
    };

    private setEffectiveUserPermissions = (
        permission: EffectivePermissions
    ) => {
        const p = setEffectivePermissions(permission);
        userPermissionStorage.set(p);
        this.effectiveUserPermissions = p;
    };

    private setActualUserPermissions = (permission: ActualPermissions) => {
        this.actualUserPermissions = setActualPermissions(permission);
    };

    private setUserBatches = (batches: Omit<Batches, 'Alert'>) => {
        this.userBatches = batches;
    };

    private addNewBatchToBatches = (batch: ListItem) => {
        this.setUserBatches({
            Values: [batch].concat(this.userBatches.Values)
        });
    };

    private addNewWorkingSetToWorkingSets = (workingSet: ListItem) => {
        this.setUserWorkingSets({
            Values: [workingSet].concat(this.userWorkingSets.Values)
        });
    };

    private setUserWorkingSets = (workingSets: Omit<WorkingSets, 'Alert'>) => {
        this.userWorkingSets = workingSets;
    };

    private setUserLoadingState = (state: boolean) => {
        this.userSettingsLoading = state;
    };

    private setPermissionsLoadingState = (state: boolean) => {
        this.permissionsLoading = state;
    };

    updateActualUserPermissions = (permission: ActualPermissions) => {
        this.setActualUserPermissions(permission);
    };

    updateEffectiveUserPermission = (permission: EffectivePermissions) => {
        this.setEffectiveUserPermissions(permission);
    };

    updateUserSettings = (settings: IUserSettings) => {
        this.setUserSettings(settings);
    };

    updateUserBatches = (batches: Batches) => {
        this.setUserBatches(batches);
    };
}
