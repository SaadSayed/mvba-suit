import makeAutoObservable from 'mobx-store-inheritance';
import { IAbstractData } from '../../abstractStores/AbstractStore';
import linkSuitAPI from '../../../api/bankruptcy/linkSuits';
import { subscribeToBroadcastChannel } from '../../abstractStores/channels';
import { ILinkedSuit } from '../../../../pages/Bankruptcy/LinkedSuits/interfaces';
import { IBroadcastChannel } from '../../../interfaces/IBroadcastChannel';
import Debug from 'debug';
import BankruptcyParticipantStore from '../participant';
import BankruptcyCaseDetailsStore from '../caseDetails';
import { toJS } from 'mobx';
import BankruptcyCaseHistoryStore from '../history';
const log = Debug('app:stores:LinkedSuitsStore');

export default class BankruptcyLinkedSuitsStore {
    requireListId: boolean = true;
    listId: string | undefined = undefined;
    registry = new Map<string, ILinkedSuit>(); // <caseId, ILinkedSuit>
    loading = false;
    updated = false;
    broadcastChannel = new BroadcastChannel('linkedSuits');
    data: IAbstractData = {
        canEdit: false,
        isView: true,
        isDisabled: false
    };
    participantStore: BankruptcyParticipantStore;
    caseDetailsStore: BankruptcyCaseDetailsStore;
    caseHistoryStore: BankruptcyCaseHistoryStore;

    constructor(
        editPermissions: boolean,
        participantStore: BankruptcyParticipantStore,
        caseDetailsStore: BankruptcyCaseDetailsStore,
        caseHistoryStore: BankruptcyCaseHistoryStore
    ) {
        this.participantStore = participantStore;
        this.caseDetailsStore = caseDetailsStore;
        this.caseHistoryStore = caseHistoryStore;
        makeAutoObservable(this);
        subscribeToBroadcastChannel(this);
        this.data.canEdit = editPermissions;
    }

    get searchList(): ILinkedSuit[] {
        if (this.registry.size === 0) {
            return [];
        }
        return toJS(Array.from(this.registry.values()));
    }

    get defaultSearchTerm(): string {
        return this.participantStore.debtorSearchList;
    }

    search = async (
        bankruptcyCaseId: string,
        searchTerms: string
    ): Promise<void> => {
        log('loading list: ', bankruptcyCaseId);
        log('search terms: ', searchTerms);
        this.setListId(bankruptcyCaseId);
        if (this.loading || !bankruptcyCaseId || !searchTerms) {
            return;
        }

        if (this.listId !== bankruptcyCaseId) {
            this.registry.clear();
            this.setListId(bankruptcyCaseId);
        }
        try {
            this.loading = true;   
            const response = await linkSuitAPI.search(
                bankruptcyCaseId,
                searchTerms
            );
            this.caseHistoryStore.loadHistory(bankruptcyCaseId, true);
            log('search response: ', response);
            if (!response || response.length === 0) {
                this.registry.clear();
                return;
            }
            this.setList(response);
        
        } catch (error) {
            console.error('Error loading list:', error);
        } finally {
            this.loading = false;
        }
    };

    linkSuits = async (
        bankruptcyCaseId: string,
        suitIds: string[]
    ): Promise<void> => {
        if (this.loading) {
            return;
        }
        if (!bankruptcyCaseId) {
            this.updated = false;
            console.error('Bankruptcy case ID and suit IDs are required');
            return;
        }
        if (this.listId !== bankruptcyCaseId) {
            this.registry.clear();
            this.updated = false;
            this.setListId(bankruptcyCaseId);
        }
        if (this.listId && this.updated) {
            console.warn(
                'Linked suits already exist for this case. Consider using a different method to link suits.'
            );
            return;
        }
        try {
            this.loading = true;
            const response = await linkSuitAPI.link(bankruptcyCaseId, suitIds);
       
            this.updated = true;
            this.loading = false; // <-- the list won't load if we don't set loading to false here
            const forceLoad = true; // Force reload to get the latest linked suits
            this.caseDetailsStore.loadLinkedSuits(bankruptcyCaseId, forceLoad);
            this.caseHistoryStore.loadHistory(bankruptcyCaseId, forceLoad);

        } catch (error) {
            console.error('Error linking suits:', error);
        } finally {
            this.loading = false;
        }
    };

    removeSuit = async (
        bankruptcyCaseId: string,
        suitIds: string[],
    ): Promise<void> => {
        try {
            this.loading = true;
            const response = await linkSuitAPI.remove(
                bankruptcyCaseId,
                suitIds
            );
            if (response) {
                this.loading = false; // <-- the list won't load if we don't set loading to false here
                const forceLoad = true; // Force reload to get the latest linked suits
                this.caseDetailsStore.loadLinkedSuits(bankruptcyCaseId, forceLoad);
                this.caseHistoryStore.loadHistory(bankruptcyCaseId, forceLoad);
            }
        } catch (error) {
            console.error('Error removing suit:', error);
        } finally {
            this.loading = false;
        }
    };

    // Consider making a simplier abstract store for this
    broadcastMessage = (msg: IBroadcastChannel<any>) => {
        this.broadcastChannel.postMessage({
            message: msg.message,
            data: msg.data,
            id: msg.id,
            routeOnDelete: msg.routeOnDelete
        });
    };

    broadcastUnsubscribe = () => {
        this.broadcastChannel.close();
    };

    setEditPermission = (canEdit: boolean) => {
        this.data.canEdit = canEdit;
    };

    setListId = (id: string) => {
        if (!id || id !== this.listId) {
            log('Setting list ID to: ', id);
            this.listId = id;
            this.registry.clear();
        }
    };

    setList = (list: ILinkedSuit[]) => {
        list.forEach((item) => {
            this.registry.set(item.id, item);
        });
    };
}
