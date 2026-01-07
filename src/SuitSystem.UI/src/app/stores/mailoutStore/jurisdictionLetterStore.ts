import { makeAutoObservable, onBecomeObserved, toJS } from 'mobx';
import mailoutAPI from '../../api/mailout';
import Debug from 'debug';
import {
    IJurisdictionLetter,
    IJurisdictionLetterListItem,
    IJurisdictionLetterSetup
} from '../../../pages/Mailouts/JurisdictionDefaults/LetterSettings/interfaces';

import { isJurisdictionLetter } from './typeGaurds';
import { IJurisdictionLetterFormData } from '../../../pages/Mailouts/JurisdictionDefaults/LetterSettings/Form/interfaces';
import LetterTemplateStore from './letterTemplateStore';
import { IListOption } from '../../interfaces/IListOption';
import { itemIdGuard } from '../utils';
import JurisdictionDefaultStore from './jurisdictionDefaultStore';
import { IBroadcastChannel } from '../../interfaces/IBroadcastChannel';
import { storage } from '../storage/storage';
import { RoutePath } from '../../../pages/Mailouts/routes';
import { subscribeToJurisdictionLetterBroadcastChannel } from './channels';
const log = Debug('app:stores:Mailouts:JursidictionLetterStore:');

export default class JurisdictionLetterStore {
    currentJurisdictionId: string | undefined = undefined;
    jurisdictionLetterRegistery = new Map<
        string,
        IJurisdictionLetter | IJurisdictionLetterListItem
    >();
    fullLetterListRegistery = new Map<string, IJurisdictionLetterListItem>();
    listUpdated = false;
    loading = false;
    letterTemplateStore;
    jurisdictionDefaultStore;
    storeName = 'JurisdictionLetterStore';
    broadcastChannel = new BroadcastChannel(this.storeName);
    lastUpdated = new Date().toISOString();

    constructor(
        letter: LetterTemplateStore,
        jurisdictionDefaultStore: JurisdictionDefaultStore,
        isAdmin: boolean
    ) {
        if (isAdmin) {
            makeAutoObservable(this);
            subscribeToJurisdictionLetterBroadcastChannel(this);
        }

        this.letterTemplateStore = letter;
        this.jurisdictionDefaultStore = jurisdictionDefaultStore;
    }

    get letterList() {
        if (
            this.listUpdated &&
            this.currentJurisdictionId &&
            this.jurisdictionLetterRegistery.size > 0
        ) {
            return Array.from(this.jurisdictionLetterRegistery.values());
        } else {
            return [];
        }
    }

    get fullLetterList() {
        if (this.fullLetterListRegistery.size > 0) {
            return Array.from(this.fullLetterListRegistery.values());
        } else {
            this.loadFullLetterList();
            return [];
        }
    }

    broadcastMessage = (msg: IBroadcastChannel<any>) => {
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

    loadFullLetterList = async () => {
        log('load full letter list');

        try {
            this.setLoadingState(true);
            /**
             * Check to make sure the jurisdiction list is loaded.
             * If not, load it first.
             */
            if (
                this.jurisdictionDefaultStore.jurisdictionDefaultRegistery
                    .size < 1
            ) {
                await this.jurisdictionDefaultStore.loadJurisdictionDefaultList();
            }

            // Get the full list of letters
            const letterList = await mailoutAPI.getFullJurisdictionLetterList();

            if (letterList && letterList.length > 0) {
                letterList.forEach((letter) => {
                    /**
                     * The Jursidiction Default Name is not included in the response.
                     * We need to look it up from the jurisdictionDefaultStore
                     */
                    letter.jurisdictionDefaultName =
                        this.jurisdictionDefaultStore.getJurisdictionNameById(
                            letter.jurisdictionDefaultId
                        );
                    this.fullLetterListRegistery.set(letter.id, letter);
                });
            }
        } catch (error) {
            log(error);
        } finally {
            this.setLoadingState(false);
        }
    };

    loadLetterListForJurisdiction = async (jurisdictionId: string, forceReload = false) => {
        // check to see if we need to reset the list.
        this.checkAndResetList(jurisdictionId, forceReload);
        // Check to see if we need to laod a new list
        if (this.listUpdated && this.currentJurisdictionId) return;

        try {
            this.setLoadingState(true);
            const letterList =
                await mailoutAPI.getJurisdictionLetterList(jurisdictionId);
            letterList.forEach((letter) => {
                letter.jurisdictionDefaultName =
                    this.jurisdictionDefaultStore.getJurisdictionNameById(
                        letter.jurisdictionDefaultId
                    );
                this.setLetter(letter);
            });

            this.setListUpdated(true);
        } catch (error) {
            log(error);
        } finally {
            this.setLoadingState(false);
        }
    };

    /**
     * Get the list of letter templates that are not in the jurisdiction letter list
     */
    getLetterTemplateListForJurisdiction = async (
        jurisdictionId: string,
        forceReload = false
    ): Promise<IListOption[]> => {
        this.checkAndResetList(jurisdictionId, forceReload);
        try {
            await this.loadLetterListForJurisdiction(jurisdictionId);

            const fullList = this.letterTemplateStore.letterListOptions;
            const letterList = this.letterList;
            const templateList = fullList.filter(
                (template) =>
                    !letterList.some(
                        (letter) => letter.letterTemplateId === template.value
                    )
            );
            return templateList;
        } catch (error) {
            log(error);
            return [];
        }
    };

    /**
     * Get the list of letter templates that are on the jurisdiction letter list
     */
    getJurisdictionLetterDefaultList = async (
        jurisdictionId: string
    ): Promise<IListOption[]> => {
        this.checkAndResetList(jurisdictionId);
        await this.loadLetterListForJurisdiction(jurisdictionId);

        const letterList = this.letterList;
        log('letter list', letterList);
        let list: IListOption[] = [];
        /**
         * NOTE: Therea are three types of ids to keep straight here.
         * {
         *   "Id": "L001C1_3311",
         *   "JurisdictionDefaultId": "L001C1",
         *   "LetterTemplateId": "3311",
         *   "LetterTemplateName": "33.11"
         * }
         **/
        if (letterList) {
            list = letterList.map((letter) => {
                return {
                    label: letter.letterTemplateName,
                    value: letter.id
                };
            });
        }
        return list;
    };

    getLetter = async (
        id: string
    ): Promise<IJurisdictionLetter | undefined> => {
        const letter = this.jurisdictionLetterRegistery.get(id);
        if (letter && isJurisdictionLetter(letter)) {
            return letter;
        } else {
            return this.loadLetter(id);
        }
    };

    loadLetter = async (
        id: string
    ): Promise<IJurisdictionLetter | undefined> => {
        try {
            this.setLoadingState(true);
            const letter = await mailoutAPI.getJurisdictionLetter(id);
            letter.jurisdictionDefaultName =
                this.jurisdictionDefaultStore.getJurisdictionNameById(
                    letter.jurisdictionDefaultId
                );
            log('loadLetter', letter);
            this.setLetter(letter);
            this.setLoadingState(false);
            return letter;
        } catch (error) {
            log(error);
            this.setLoadingState(false);
        }
    };

    createLetter = async (
        jurisdictionId: string,
        letterTemplateId: string
    ): Promise<IJurisdictionLetter | undefined> => {
        try {
            this.loading = true;
            const letter = await mailoutAPI.createJurisdictionLetter(
                jurisdictionId,
                letterTemplateId
            );
            this.broadcastMessage({
                message: 'reload',
                id: jurisdictionId
            });
            this.setLetter(letter);
            this.loading = false;
            return letter;
        } catch (error) {
            log(error);
            this.loading = false;
        }
    };

    updateLetter = async (
        letterId: string,
        data: IJurisdictionLetterFormData
    ): Promise<IJurisdictionLetter | undefined> => {
        try {
            this.loading = true;
            const letter = await mailoutAPI.updateJurisdictionLetter(
                letterId,
                data
            );
            this.setLetter(letter);
            this.loading = false;
            this.broadcastMessage({
                message: 'reload',
                id: letter.jurisdictionDefaultId
            });
            return letter;
        } catch (error) {
            log(error);
            this.loading = false;
        }
    };

    deleteLetter = async (letterId: string): Promise<void> => {
        try {
            this.setLoadingState(true);
            await mailoutAPI.deleteJurisdictionLetter(letterId);
            this.removeLetter(letterId);
            this.broadcastMessage({
                message: 'delete',
                id: this.currentJurisdictionId,
                routeOnDelete: RoutePath.JuridictionLetterList
            });
            this.setLoadingState(false);
        } catch (error) {
            log(error);
            this.setLoadingState(false);
        }
    };

    private setCurrentJurisdictionDefaultId = (id: string) => {
        this.currentJurisdictionId = id;
    };

    private setListUpdated = (state: boolean) => {
        this.listUpdated = state;
    };

    private setLoadingState = (state: boolean) => {
        this.loading = state;
    };

    private setLetter = (
        letter: IJurisdictionLetter | IJurisdictionLetterListItem
    ) => {
        itemIdGuard(letter);
        this.jurisdictionLetterRegistery.set(letter.id, letter);
        this.setLastUpdated();
    };

    private removeLetter = (id: string) => {
        this.jurisdictionLetterRegistery.delete(id);
    };

    private checkAndResetList = (jurisdictionId: string, forceReload = false) => {
        if (this.currentJurisdictionId !== jurisdictionId || forceReload) {
            this.listUpdated = false;
            this.jurisdictionLetterRegistery.clear();
            this.setCurrentJurisdictionDefaultId(jurisdictionId);
            this.setListUpdated(false);
        }
    };
}
