import makeAutoObservable from 'mobx-store-inheritance';
import { addAbstractStore } from '../../abstractStores/AbstractStore';
import caseHistoryAPI from '../../../api/bankruptcy/caseHistory';
import {
    BankruptcyCaseEventFilterType,
    IBankruptcyCaseHistory,
    IBankruptcyCaseHistoryFormData
} from '../../../../pages/Bankruptcy/CaseHistory/interface';
import { subscribeToBroadcastChannel } from '../../abstractStores/channels';
import { DeleteAPI } from '../../abstractStores/interfaces';
import { SortBy } from '../../../../components/DataGrid/Components/ColumnHeaders/Filter/interfaces';
import { filterEventTypes } from './filterEventTypes';
import { toJS } from 'mobx';
import { BankruptcyRootStore } from '../store';
import { isString } from '../../../utilities/types/isString';

class DefineStore {
    storeName = 'BankruptcyCaseHistoryStore';
    itemName = 'bankruptcy case history comment';
    broadcastChannel = new BroadcastChannel('bankruptcyCaseHistory');
    routeOnDelete = '/bankruptcy/caseHistory';
    registry = new Map<string, IBankruptcyCaseHistory>();
    loadListAPI = caseHistoryAPI.getEventHistory;
    getItemAPI = () => {
        console.log('No implmeneted API for get single case history item');
    };
    createItemAPI = caseHistoryAPI.createEventComment;
    updateItemAPI = caseHistoryAPI.updateEventComment;
    deleteItemAPI = caseHistoryAPI.deleteEventComment;
}

export const DEFAULT_FILTER = [
    BankruptcyCaseEventFilterType.CaseStatus,
    BankruptcyCaseEventFilterType.Comments,
    BankruptcyCaseEventFilterType.LinkedSuits,
    BankruptcyCaseEventFilterType.Documents
];

export default class BankruptcyCaseHistoryStore extends addAbstractStore(
    DefineStore
) {
    constructor(editPermissions: boolean, rootStore: BankruptcyRootStore) {
        super();
        this.setEditPermission(editPermissions);
        this.rootStore = rootStore;
        makeAutoObservable(this);
        this.setRequireListId(true);
        subscribeToBroadcastChannel<IBankruptcyCaseHistoryFormData>(this);
    }
    rootStore: BankruptcyRootStore;
    categoryEventTypeFilter: BankruptcyCaseEventFilterType[] = DEFAULT_FILTER;
    sortBy: SortBy = 'none';

    get historyList(): IBankruptcyCaseHistory[] {
        // Check to see if the list id matces the BankruptcyRootStore current case id
        if (
            isString(this.rootStore.caseDetailsStore?.listId) &&
            this.listId !== this.rootStore.caseDetailsStore?.listId
        ) {
            this.loadHistory(
                this.rootStore.caseDetailsStore?.listId as string,
                true
            );
            return [];
        }

        const list: IBankruptcyCaseHistory[] = this.list;
        const filtered = filterEventTypes(
            toJS(this.categoryEventTypeFilter),
            toJS(list)
        );
        return filtered.sort((a, b) => {
            if (this.sortBy === 'asc') {
                return a.eventCategory.label.localeCompare(
                    b.eventCategory.label
                );
            } else if (this.sortBy === 'desc') {
                return b.eventCategory.label.localeCompare(
                    a.eventCategory.label
                );
            }
            return (
                new Date(b.createDate).getTime() -
                new Date(a.createDate).getTime()
            );
        });
    }

    setCategoryFilter = (selections: BankruptcyCaseEventFilterType[]) => {
        this.categoryEventTypeFilter = selections;
    };

    setSortBy = (sortBy: SortBy) => {
        this.sortBy = sortBy;
    };

    loadHistory = async (id: string, forceLoad = false): Promise<void> => {
        this.setCategoryFilter(DEFAULT_FILTER);
        this.sortBy = 'none';
        await this.loadList(id, forceLoad);
    };

    getComment = async (
        id: string,
        commentId: string
    ): Promise<IBankruptcyCaseHistory | undefined> => {
        // TODO add a get comment API.
        //  https://github.com/mvbalaw/mvba-suit/issues/574
        await this.loadHistory(id, true);
        return this.registry.get(commentId);
    };

    createComment = async (
        data: IBankruptcyCaseHistoryFormData
    ): Promise<IBankruptcyCaseHistory | undefined> => {
        return await this.createItem(data);
    };

    updateComment = async (
        data: IBankruptcyCaseHistoryFormData,
        id: string
    ): Promise<IBankruptcyCaseHistory | undefined> => {
        return await this.updateItem(data, id);
    };

    deleteComment = async (data: DeleteAPI) => {
        this.deleteItem(data);
    };
}
