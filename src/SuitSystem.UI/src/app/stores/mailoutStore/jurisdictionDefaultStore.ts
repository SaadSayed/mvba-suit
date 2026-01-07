import { makeAutoObservable, onBecomeObserved, toJS } from 'mobx';
import mailoutAPI from '../../api/mailout';
import Debug from 'debug';
import {
    IJurisdictionDefault,
    IJurisdictionDefaultListItem
} from '../../../pages/Mailouts/JurisdictionDefaults/interfaces';
import { IListOption } from '../../interfaces/IListOption';
import { IJurisdictionDefaultFormData } from '../../../pages/Mailouts/JurisdictionDefaults/DefaultSettings/interfaces';
import { itemIdGuard } from '../utils';
import {
    JurisdictionDefaultSettings,
    jurisdictionDefaultSettingsStorage,
    storage
} from '../storage/storage';
import { TableRowId } from '@fluentui/react-components';
import { IGenerateSampleLettersFormData } from '../../../pages/Mailouts/MassAction/GenerateSampleLetters/interfaces';
import { IBroadcastChannel } from '../../interfaces/IBroadcastChannel';
import { subscribeToJurisdictionDefaultBoadcastChannel } from './channels';
import { RootMailoutStoreStore } from '.';
const log = Debug('app:stores:Mailouts:JursidictionDefaultStore');

export default class JurisdictionDefaultStore {
    jurisdictionDefaultRegistery = new Map<
        string,
        IJurisdictionDefaultListItem | IJurisdictionDefault
    >();
    jurisdictions: IListOption[] = [];
    listUpdated = false;
    loading = false;
    updating = false;
    jurisdictionDefaultSettings: JurisdictionDefaultSettings = {
        viewMassEdit: true,
        jurisdictionLetterDefaultIds: []
    };
    storeName = 'JurisdictionDefaultStore';
    broadcastChannel = new BroadcastChannel('JurisdictionDefaultStore');
    lastUpdated = new Date().toISOString();
    rootStore: RootMailoutStoreStore;

    constructor(isAdmin: boolean, rootStore: RootMailoutStoreStore) {
        this.rootStore = rootStore;
        if (isAdmin) {
            log('JurisdictionDefaultStore constructor called');
            makeAutoObservable(this);
            onBecomeObserved(
                this,
                'jurisdictionDefaultsList',
                this.loadJurisdictionDefaultList
            );
            onBecomeObserved(
                this,
                'jurisdictionList',
                this.loadJurisdictionDefaultList
            );

            subscribeToJurisdictionDefaultBoadcastChannel(this);
        }
    }

    get jurisdictionList() {
        return toJS(this.jurisdictions);
    }

    get jurisdictionDefaultsList() {
        if (this.listUpdated) {
            return Array.from(this.jurisdictionDefaultRegistery.values());
        } else {
            this.loadJurisdictionDefaultList();
            return [];
        }
    }

    get isUpdating() {
        return this.loading;
    }
    broadcastMessage = (
        msg: IBroadcastChannel<IJurisdictionDefaultFormData>
    ) => {
        this.broadcastChannel.postMessage({
            message: msg.message,
            data: msg.data,
            id: msg.id,
            routeOnDelete: msg.routeOnDelete
        });
    };

    setLastUpdated = () => {
        const date = new Date().toISOString();
        this.lastUpdated = date;
        storage.set(this.storeName, date);
    };

    toggleViewMassEdit = () => {
        this.jurisdictionDefaultSettings.viewMassEdit =
            !this.jurisdictionDefaultSettings.viewMassEdit;
        jurisdictionDefaultSettingsStorage.set(
            this.jurisdictionDefaultSettings
        );
    };

    setJurisdictionLetterDefaultIds = (ids: TableRowId[]) => {
        this.jurisdictionDefaultSettings.jurisdictionLetterDefaultIds = ids;
        jurisdictionDefaultSettingsStorage.set(
            this.jurisdictionDefaultSettings
        );
    };

    getJurisdictionNameById = (id: string) => {
        const jur = this.jurisdictionDefaultRegistery.get(id);
        if (jur) {
            return jur.jurisdictionName;
        } else {
            return '';
        }
    };

    getJurisdictionDefaultById = async (
        id: string
    ): Promise<IJurisdictionDefault | undefined> => {
        const jurDefault = await this.loadJurisdictionDefault(id);
        return toJS(jurDefault);
    };

    updateJurisdictionDefault = async (
        id: string,
        data: IJurisdictionDefaultFormData
    ): Promise<IJurisdictionDefault | undefined> => {
        this.updating = true;
        try {
            const jurDefault = await mailoutAPI.updateJurisdictionDefault(
                id,
                data
            );
            this.setDefault(jurDefault);
            this.broadcastMessage({
                message: 'update',
                data,
                id: jurDefault.id
            });
            this.rootStore.jurisdictionLetterStore.loadLetterListForJurisdiction(id, true)
            return jurDefault;
        } catch (error) {
            console.error(error);
        } finally {
            this.updating = false;
        }
    };

    loadSettings = () => {
        const settings = jurisdictionDefaultSettingsStorage.get();
        if (!settings) {
            jurisdictionDefaultSettingsStorage.set(
                this.jurisdictionDefaultSettings
            );
        } else {
            this.jurisdictionDefaultSettings = settings;
        }
    };

    loadJurisdictionDefault = async (
        id: string
    ): Promise<IJurisdictionDefault | undefined> => {
        this.loading = true;
        const jur = this.getDefaultFromRegistery(id);
        if (jur && jur.hasOwnProperty('contactName')) {
            this.loading = false;
            return jur as IJurisdictionDefault;
        } else {
            try {
                const jurDef = await mailoutAPI.getJurisdictionDefault(id);
                log('jurDef: ', jurDef);
                this.setDefault(jurDef);
                this.loading = false;
                return jurDef;
            } catch (error) {
                this.loading = false;
                console.error(error);
            }
        }
    };

    generateSampleLetters = async (data: IGenerateSampleLettersFormData) => {
        try {
            const response = await mailoutAPI.generateSampleLetters(
                data,
                this.jurisdictionDefaultSettings
                    .jurisdictionLetterDefaultIds as string[]
            );
            this.setJurisdictionLetterDefaultIds([]);
            return response;
        } catch (error) {
            console.error(error);
        }
    };

    downloadJurisdictionDefaultCSV = async () => {
        try {
            const response = await mailoutAPI.downloadJurisdictionDefaultCSV();
            return response;
        } catch (error) {
            console.error(error);
        }
    };

    loadJurisdictionDefaultList = async () => {
        if (this.listUpdated) return;
        this.loadSettings();
        this.loading = true;
        try {
            const jurisdictionList: IListOption[] = [];
            const list = await mailoutAPI.getJurisdictionDefaultsList();
            list.forEach((d) => {
                this.setDefault(d);
                jurisdictionList.push({
                    value: d.id,
                    label: d.jurisdictionName
                });
            });
            this.jurisdictions = jurisdictionList;
            this.setListUpdated(true);
            this.loading = false;
            return list;
        } catch (error) {
            this.loading = false;
            console.error(error);
        }
    };

    private getDefaultFromRegistery = (id: string) => {
        return this.jurisdictionDefaultRegistery.get(id);
    };

    private setDefault = (
        jurDefault: IJurisdictionDefaultListItem | IJurisdictionDefault
    ) => {
        itemIdGuard(jurDefault);
        this.jurisdictionDefaultRegistery.set(jurDefault.id, jurDefault);
        this.setLastUpdated();
    };

    private setListUpdated = (state: boolean) => {
        this.listUpdated = state;
    };
}
