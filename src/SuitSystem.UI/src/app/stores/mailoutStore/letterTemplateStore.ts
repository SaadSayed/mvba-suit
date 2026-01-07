import { makeAutoObservable, onBecomeObserved, toJS } from 'mobx';
import {
    ILetterTemplate,
    ILetterTemplateData
} from '../../../pages/Mailouts/LetterTemplates/LetterTemplate/interfaces';
import { ILetterTemplateListItem } from '../../../pages/Mailouts/LetterTemplates/List/interfaces';
import mailoutAPI from '../../api/mailout';
import Debug from 'debug';
import { IListOption } from '../../interfaces/IListOption';
import { getNewSortOrder, itemIdGuard } from '../utils';
import { subscribeToLetterTemplateBoadcastChannel } from './channels';
import { IBroadcastChannel } from '../../interfaces/IBroadcastChannel';
import { storage } from '../storage/storage';
import { RootStore } from '../store';
import { RootMailoutStoreStore } from '.';
const log = Debug('app:stores:MassMailingStore');

export default class LetterTemplateStore {
    letterTemplateRegistry = new Map<
        string,
        ILetterTemplate | ILetterTemplateListItem
    >();
    listUpdated = false;
    letterList: IListOption[] = [];
    loading = false;
    updating = false;
    lastUpdated = new Date().toISOString();
    storeName = 'LetterTemplateStore';
    broadcastChannel = new BroadcastChannel(this.storeName);
    rootStore: RootMailoutStoreStore;

    constructor(isAdmin: boolean, rootStore: RootMailoutStoreStore) {
        this.rootStore = rootStore;
        if (isAdmin) {
            log('LetterTemplateStore constructor called');
            makeAutoObservable(this);
            onBecomeObserved(
                this,
                'letterListOptions',
                this.loadLetterTemplateList
            );
            onBecomeObserved(
                this,
                'letterIdList',
                this.loadLetterTemplateList
            );
            subscribeToLetterTemplateBoadcastChannel(this);
        }
    }

    get letterListOptions() {
        if (this.listUpdated) {
            return this.letterList;
        } else {
            this.loadLetterTemplateList();
            return [];
        }
    }

    get LetterTemplateList() {
        if (this.listUpdated) {
            return Array.from(this.letterTemplateRegistry.values());
        } else {
            this.loadLetterTemplateList();
            return [];
        }
    }

    get letterIdList() {
        if (this.listUpdated) {
            const arr = Array.from(this.letterTemplateRegistry.values());
            arr.sort((a, b) => a.displayOrderNumber - b.displayOrderNumber);
            return arr.map((obj) => obj.id);
        } else {
            return [];
        }
    }

    get isUpdating() {
        return this.loading;
    }

    broadcastMessage = (msg: IBroadcastChannel<ILetterTemplateData>) => {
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

    setSortOrder = async (fromIndex: number, toIndex: number) => {
        log('sort order', fromIndex, toIndex);
        const idList = this.letterIdList;

        const newSortArr = getNewSortOrder(fromIndex, toIndex, idList);
        if (!newSortArr) return;
        log('new sort order', newSortArr);
        try {
            await mailoutAPI.setSortOrder({ idList: newSortArr });
            this.broadcastMessage({
                message: 'reload'
            });
            this.resetAndLoad();
        } catch (error) {
            log(error);
        }
    };

    resetAndLoad = async () => {
        this.listUpdated = false;
        this.letterTemplateRegistry.clear();
        await this.loadLetterTemplateList();
    };

    getLetterTemplateById = async (
        id: string
    ): Promise<ILetterTemplate | undefined> => {
        const letterTemplate = await this.loadLetterTemplate(id);
        return toJS(letterTemplate);
    };

    loadLetterTemplate = async (
        id: string
    ): Promise<ILetterTemplate | undefined> => {
        this.loading = true;
        const letter = this.getLetterFromRegistry(id);
        if (letter && letter.hasOwnProperty('letterCode')) {
            this.loading = false;
            return letter as ILetterTemplate;
        } else {
            try {
                const letterTemplate = await mailoutAPI.getLetter(id);
                if (letterTemplate) {
                    this.setLetterTemplate(letterTemplate as ILetterTemplate);
                }
                this.loading = false;
                return letterTemplate;
            } catch (error) {
                this.loading = false;
            }
        }
    };

    loadLetterTemplateList = async () => {
        if (this.listUpdated) return;

        this.loading = true;
        try {
            const letterList: IListOption[] = [];
            const list = await mailoutAPI.getLetterTemplateList();

            if (list && list.length > 0) {
                list.forEach((letter) => {
                    this.setLetterTemplate(letter);
                    if (letter.status === 'Active') {
                        letterList.push({
                            value: letter.id,
                            label: letter.name
                        });
                    }
                });
            }
            this.letterList = letterList;
            this.listUpdated = true;
            this.loading = false;
            return list;
        } catch (error) {
            log(error);
            this.loading = false;
        }
    };

    updateLetterTemplate = async (
        id: string,
        letterTemplateData: ILetterTemplateData
    ) => {
        this.updating = true;
        try {
            const letterTemplate = await mailoutAPI.updateLetter(
                id,
                letterTemplateData
            );
            this.setLetterTemplate(letterTemplate);
            this.broadcastMessage({
                message: 'update',
                id,
                data: letterTemplateData
            });
            this.rootStore.jurisdictionLetterStore.jurisdictionLetterRegistery.clear();
        } catch (error) {
            log(error);
        } finally {
            this.updating = false;
        }
    };

    toggleIsActive = async (id: string) => {
        const letter = this.getLetterFromRegistry(id);
        const updatedStatus = letter?.status === 'Active' ? false : true;
        if (letter) {
            try {
                const updated = await mailoutAPI.setIsActive({
                    id,
                    isActive: updatedStatus,
                    letter
                });
                // Updating the letter status affects all the other letters order priorities
                // We have to reload the list
                this.broadcastMessage({
                    message: 'reload',
                    id
                });
                this.resetAndLoad();
            } catch (error) {
                log(error);
            }
        }
    };

    createLetterTemplate = async (letterTemplateData: ILetterTemplateData) => {
        this.updating = true;
        try {
            const letterTemplate =
                await mailoutAPI.createLetter(letterTemplateData);
            this.setLetterTemplate(letterTemplate);
            this.updating = false;

            this.letterTemplateRegistry.clear();
            this.listUpdated = false;
            this.loadLetterTemplateList();

            this.broadcastMessage({
                message: 'reload',
                id: letterTemplate.id
            });
            return letterTemplate;
        } catch (error) {
        } finally {
            this.updating = false;
        }
    };

    private getLetterFromRegistry = (id: string) => {
        return this.letterTemplateRegistry.get(id);
    };

    private setLetterTemplate = (
        letterTemplate: ILetterTemplate | ILetterTemplateListItem
    ) => {
        itemIdGuard(letterTemplate);
        this.letterTemplateRegistry.set(letterTemplate.id, letterTemplate);
        this.setLastUpdated();
    };
}
