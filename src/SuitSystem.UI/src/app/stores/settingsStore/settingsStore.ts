import { IUserPreference } from "../userSettings/interfaces";
import { IBroadcastChannel } from '../../interfaces/IBroadcastChannel';
import makeAutoObservable from 'mobx-store-inheritance'
import settingsAPI from '../../api/settings';
import { addAbstractStore } from "../abstractStores/AbstractStore";

class DefineStore {
    storeName = 'SettingsStore';
    itemName = 'user setting'
    broadcastChannel = new BroadcastChannel('user-settings');
    registry = new Map<string, IUserPreference>();
    loadListAPI = settingsAPI.List;
    getItemAPI = settingsAPI.Get;
    createItemAPI = settingsAPI.Create;
    updateItemAPI = settingsAPI.Update;
    deleteItemAPI = settingsAPI.Delete;
    routeOnDelete = '';
}

export default class SettingsStore extends addAbstractStore(
    DefineStore
) {
    constructor() {
        super();
        makeAutoObservable(this);
        this.setRequireListId(true);
    }
}