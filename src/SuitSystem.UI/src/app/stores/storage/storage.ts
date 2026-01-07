import { IUserPermission, IUserSettings } from '../userStore/interfaces';
import { PageType } from '../pagination';
import { GRID_VIEW_STORAGE_KEY, IUserGridView, IUserMultiselect, MULTISELECT_STORAGE_KEY } from '../interfaces';
import { arrayMove } from '../../utilities/arrays/arrayMove';
import { TableRowId } from '@fluentui/react-components';

export const storage = {
    get: (key: string): string | null => {
        const result = localStorage.getItem(key);
        if (!result) return null;
        try {
            return JSON.parse(result);
        } catch {
            return result;
        }
    },
    set: (key: string, value: string | object | []): void => {
        localStorage.setItem(
            key,
            typeof value === 'string' ? value : JSON.stringify(value)
        );
    },
    remove: (key: string): void => {
        localStorage.removeItem(key);
    },
    clear: (): void => {
        localStorage.clear();
    }
};



export const userSettingsStorage = {
    get: () => {
        const settings = storage.get('userSettings') as unknown as
            | IUserSettings
            | undefined;
        if (!settings) return undefined;
        return {
            loginName: settings.loginName,
            userId: settings.userId,
            userDisplayName: settings.userDisplayName,
            defaultBatch: settings.defaultBatch,
            defaultWorkingSet: settings?.defaultWorkingSet,
            lastUpdated: new Date(settings.lastUpdated)
        };
    },
    set: (userSettings: IUserSettings) => {
        storage.set('userSettings', userSettings);
    },
    remove: () => {
        storage.remove('userSettings');
    }
};

export const userPermissionStorage = {
    get: () => {
        const permissions = storage.get('userPermissions') as unknown as
            | IUserPermission
            | undefined;
        if (!permissions) return undefined;
        return permissions;
    },
    set: (permissions: IUserPermission) => {
        storage.set('userPermissions', permissions);
    },
    remove: () => {
        storage.remove('userPermissions');
    }
};

export const userGridViewStorage = {
    get: () => {
        const gridView = storage.get(GRID_VIEW_STORAGE_KEY) as unknown as
            | IUserGridView
            | undefined;
        if (!gridView) { 
            storage.set(GRID_VIEW_STORAGE_KEY, 'cardView');
            return 'cardView';
        }
        return gridView;
    },
    set: (gridView: IUserGridView) => {
        storage.set('gridView', gridView);
    },
};

export const userMultiselectStorage = {
    get: () => {
        const multiselect = storage.get(MULTISELECT_STORAGE_KEY) as unknown as
            | IUserMultiselect
            | undefined;
        if (!multiselect) { 
            storage.set(MULTISELECT_STORAGE_KEY, 'left-right-selector');
            return 'left-right-selector';
        }
        return multiselect;
    },
    set: (multiselect: IUserMultiselect) => {
        storage.set(MULTISELECT_STORAGE_KEY, multiselect);
    },
};

export const paginationStorage = {
    get: () => {
        const pageSize = storage.get('pageSize') || '100';
        const pageType = storage.get('defaultPagerType') || 'page';
        return {
            pageSize: parseFloat(pageSize),
            pageType
        };
    },
    setPageSize: (pageSize: number) => {
        storage.set('pageSize', pageSize.toString());
    },
    setPageType: (pageType: PageType) => {
        storage.set('defaultPagerType', pageType);
    }
};

/**
 * Storage for the work order history
 * Work Order History is a list of the last 20 searches
 * History is a WorkOrderHistory[] of work order ids and titles
 */
export type WorkOrderHistory = {
    id: string;
    title: string;
}
export const workOrderHistoryStorage = {
    get: () => {
        const history = storage.get('workOrderHistory') as unknown as
            | WorkOrderHistory[]
            | undefined;
        if (!history) return [];
        return history;
    },
    set: (id: string, title: string) => {
        let list = storage.get('workOrderHistory')
         let arr: WorkOrderHistory[] = [];
        if (!list) {
            arr.push({ id, title});
            storage.set('workOrderHistory', arr);
        } else  {
            if (Array.isArray(list)) {
                arr = list;
                // Only keep the last 20 searches
                if (arr.length >= 20) {
                    arr.shift();
                }   
            }

            if (arr.find(history => history.id === id)) {
                const index = arr.findIndex(history => history.id === id);
                const updateArr = arrayMove(arr, index, arr.length - 1);
                storage.set('workOrderHistory', updateArr);
                return;
            }
            arr.push({id, title});
            storage.set('workOrderHistory', arr);
        }
    },
    remove: () => {
        storage.remove('workOrderHistory');
    }
};

export type JurisdictionDefaultSettings ={
    viewMassEdit: boolean;
    jurisdictionLetterDefaultIds: TableRowId[];
}

export const jurisdictionDefaultSettingsStorage = {
    get: () => {
        const settings = storage.get('jurisdictionDefaultSettings') as unknown as
            | JurisdictionDefaultSettings
            | undefined;
        if (!settings) return undefined;
        return {
            viewMassEdit: settings.viewMassEdit,
            jurisdictionLetterDefaultIds: settings.jurisdictionLetterDefaultIds
        };
    },
    set: (settings: JurisdictionDefaultSettings) => {
        storage.set('jurisdictionDefaultSettings', settings);
        window.dispatchEvent(new Event("jurisdictionDefaultSettings"));
    },
}