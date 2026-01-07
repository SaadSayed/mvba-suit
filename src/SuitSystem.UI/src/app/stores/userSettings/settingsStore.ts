import {
    ICreateUserSetting,
    IUpdateUserSetting,
    IUserPreference,
    
} from './interfaces';
import { IBroadcastChannel } from '../../interfaces/IBroadcastChannel';
import makeAutoObservable from 'mobx-store-inheritance';
import settingsAPI from '../../api/settings';
import { addAbstractStore } from '../abstractStores/AbstractStore';
import { RootStore, rootStore } from '../store';

class DefineStore {
    storeName = 'SettingsStore';
    itemName = 'user setting';
    broadcastChannel = new BroadcastChannel('user-settings');
    registry = new Map<string, IUserPreference>();
    loadListAPI = settingsAPI.List;
    getItemAPI = settingsAPI.Get;
    createItemAPI = settingsAPI.Create;
    updateItemAPI = settingsAPI.Update;
    deleteItemAPI = settingsAPI.Delete;
    routeOnDelete = '';
}

export default class SettingsStore extends addAbstractStore(DefineStore) {
    constructor(rootStore: RootStore) {
        super();
        this.setEditPermission(true)
        makeAutoObservable(this);
        this.setRequireListId(true);
    }

    loadSettings = async () => {
        if (!this.listId) {
            console.warn(
                'SettingsStore: listId is not set. Cannot load settings.'
            );
            return;
        }
        await this.loadList(this.listId);
    }

    updateSetting = async (setting: IUserPreference) => {
        console.log('Updating setting:', setting);
        await this.updateItem(setting, setting.id, setting.apiId);
    };

    createSetting = async (setting: ICreateUserSetting) => {
        if (this.loading || !this.listId) { 
            console.warn(
                'SettingsStore: Cannot create setting while loading or listId is not set.'
            );
            return;
        }
        console.log('Creating setting:', setting);
        await this.createItem(setting);
    }

    /**
     * Components can use this to ensure a setting is registered in the store.
     * If it doesn't exist, it will be created.
     * @param setting IUserPreference
     */
    registerSetting = (setting: ICreateUserSetting) => {
        // check registry for existing setting with same id
        if (this.loading || !this.listId) {
            console.warn(
                'SettingsStore: Cannot register setting while loading or listId is not set.'
            );
            return;
        }
        const exists = this.registry.has(setting.id);
        if (!exists && !this.loading) {
            this.createSetting(setting);
        } 
    }
}
