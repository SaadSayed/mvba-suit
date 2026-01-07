import makeAutoObservable from 'mobx-store-inheritance';
import { addAbstractStore } from '../../abstractStores/AbstractStore';
import attorneyAPI from '../../../api/bankruptcy/attorney';
import { subscribeToBroadcastChannel } from '../../abstractStores/channels';
import { DeleteAPI } from '../../abstractStores/interfaces';
import {
    IBankruptcyAttorney,
    IBankruptcyAttorneyFormData
} from '../../../../pages/Bankruptcy/Attorney/interfaces';
import { IListOption } from '../../../interfaces/IListOption';
import { IUserGridView } from '../../interfaces';
import { attorneyGridViewStorage } from '../storage/userViewSettings';
import { BankruptcyRootStore } from '../store';

class DefineStore {
    storeName = 'BankruptcyAttorneyStore';
    itemName = 'bankruptcy case attorney';
    broadcastChannel = new BroadcastChannel('bankruptcyCaseAttorney');
    routeOnDelete = '/bankruptcy/';
    registry = new Map<string, IBankruptcyAttorney>();
    loadListAPI = attorneyAPI.getAttorneyList;
    getItemAPI = attorneyAPI.getAttorney;
    createItemAPI = attorneyAPI.createAttorney;
    updateItemAPI = attorneyAPI.updateAttorney;
    deleteItemAPI = attorneyAPI.deleteAttorney;
}

export default class BankruptcyAttorneyStore extends addAbstractStore(
    DefineStore
) {
    constructor(editPermissions: boolean, rootStore: BankruptcyRootStore) {
        super();
        this.setEditPermission(editPermissions);
        this.rootStore = rootStore;
        makeAutoObservable(this);
        this.setRequireListId(true);
        subscribeToBroadcastChannel<IBankruptcyAttorneyFormData>(this);
    }
    gridView: IUserGridView = attorneyGridViewStorage.get();
    rootStore: BankruptcyRootStore;

    get attorneyList(): IBankruptcyAttorney[] {
        // sort the attorneys by name
        return Array.from(this.registry.values()).sort((a, b) =>
            a.name.localeCompare(b.name)
        );
    }

    get attorneyListOptions(): IListOption[] {
        const list: IListOption[] = [];
        this.registry.forEach((attorney) => {
            list.push({
                value: attorney.id,
                label: attorney.name
            });
        });
        return list;
    }

    loadAttorneys = async (id: string, forceLoad = false): Promise<void> => {
        this.routeOnDelete = `/bankruptcy/${id}/attorneys`;
        await this.loadList(id, forceLoad);
    };

    getAttorney = async (
        id: string
    ): Promise<IBankruptcyAttorney | undefined> => {
        return this.getItem(id);
    };

    getAttorneyListByIds = async (
        ids: string[]
    ): Promise<IBankruptcyAttorney[]> => {
        if (ids.length === 0) return [];
        const attorneys: IBankruptcyAttorney[] = [];
        for (const id of ids) {
            const attorney = await this.getAttorney(id);
            if (attorney) {
                attorneys.push(attorney);
            }
        }
        return attorneys;
    };

    createAttorney = async (
        data: IBankruptcyAttorneyFormData
    ): Promise<IBankruptcyAttorney | undefined> => {
        const created = await this.createItem(data);
        if (created) {
            this.rootStore.participantStore.loadParticipants(
                this.listId as string,
                true
            );
            return created;
        }
    };

    updateAttorney = async (
        data: IBankruptcyAttorneyFormData,
        id: string
    ): Promise<IBankruptcyAttorney | undefined> => {
        const updated = await this.updateItem(data, id);
        if (updated) {
            this.rootStore.participantStore.loadParticipants(
                this.listId as string,
                true
            );
            return updated;
        }
    };

    deleteAttorney = async (data: DeleteAPI) => {
        this.deleteItem(data);
        this.rootStore.participantStore.loadParticipants(
            this.listId as string,
            true
        );
    };

    setGridView = (view: IUserGridView) => {
        this.gridView = view;
        attorneyGridViewStorage.set(view);
        this.broadcastMessage({
            message: 'gridView',
            data: {
                view
            }
        });
    };
}
