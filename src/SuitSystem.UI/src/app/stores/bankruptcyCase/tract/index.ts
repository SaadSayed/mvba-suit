import makeAutoObservable from 'mobx-store-inheritance';
import { addAbstractStore } from '../../abstractStores/AbstractStore';
import tractAPI from '../../../api/bankruptcy/tract';
import { subscribeToBroadcastChannel } from '../../abstractStores/channels';
import { DeleteAPI } from '../../abstractStores/interfaces';
import {
    IBankruptcyTract,
    IBankruptcyTractFormData
} from '../../../../pages/Bankruptcy/Tract/interfaces';
import { getNewSortOrder } from '../../utils';
import {
    IListOption,
    IListOptionWithId
} from '../../../interfaces/IListOption';
import BankruptcyPropertyAccountStore from '../propertyAccounts';
import { IUserGridView } from '../../interfaces';
import { tractGridViewStorage } from '../storage/userViewSettings';
import { root } from 'postcss';
import { BankruptcyRootStore } from '../store';
import BankruptcyCaseDetailsStore from '../caseDetails';
import { isString } from '../../../utilities/types/isString';
import { userPermissionStorage } from '../../storage/storage';

class DefineStore {
    storeName = 'BankruptcyTractStore';
    itemName = 'bankruptcy case tract';
    broadcastChannel = new BroadcastChannel('bankruptcyCaseTract');
    routeOnDelete = '/bankruptcy';
    registry = new Map<string, IBankruptcyTract>();
    loadListAPI = tractAPI.getTractList;
    getItemAPI = tractAPI.getTract;
    createItemAPI = tractAPI.createTract;
    updateItemAPI = tractAPI.updateTract;
    deleteItemAPI = tractAPI.deleteTract;
}

export default class BankruptcyTractStore extends addAbstractStore(
    DefineStore
) {
    constructor(editPermissions: boolean, rootStore: BankruptcyRootStore) {
        super();
        this.setEditPermission(editPermissions);
        makeAutoObservable(this);
        this.setRequireListId(true);
        subscribeToBroadcastChannel<IBankruptcyTractFormData>(this);
        this.propertyAccountStore = rootStore.propertyAccountStore;
        this.caseDetailsStore = rootStore.caseDetailsStore;
    }
    gridView: IUserGridView = tractGridViewStorage.get();
    propertyAccountStore: BankruptcyPropertyAccountStore;
    caseDetailsStore: BankruptcyCaseDetailsStore;
    isSplittingOrMerging = false;
    isUpdatingSortOrder = false;
    batchAccountsNotOnBankruptcy: IListOptionWithId[] = [];
    loadingBatches = false;

    get tractList(): IBankruptcyTract[] {
        return Array.from(this.registry.values()).sort(
            (a, b) => a.displayOrderNumber - b.displayOrderNumber
        );
    }

    get activeTractList(): IBankruptcyTract[] {
        return Array.from(this.registry.values())
            .filter((tract: IBankruptcyTract) => tract.isActive)
            .sort((a, b) => a.displayOrderNumber - b.displayOrderNumber);
    }

    get inactiveTractList(): IBankruptcyTract[] {
        return Array.from(this.registry.values())
            .filter((tract: IBankruptcyTract) => !tract.isActive)
            .sort((a, b) => a.displayOrderNumber - b.displayOrderNumber);
    }

    get tractIdList() {
        if (this.listUpdated) {
            const arr = Array.from(this.list.values());
            arr.sort((a, b) => a.displayOrder - b.displayOrder);
            return arr.map((obj) => obj.id);
        } else {
            return [];
        }
    }

    loadBatchAccountsNotOnBankruptcy = async (): Promise<void> => {
        if (!this.listId) return;
        try {
            this.loadingBatches = true;
            const response = await tractAPI.getBatchAccountsNotOnBankruptcy(
                this.listId
            );
            if (response.bankruptcyCaseId !== this.listId) {
                this.batchAccountsNotOnBankruptcy = [];
            } else {
                this.batchAccountsNotOnBankruptcy = response.list;
            }
        } catch (error) {
            console.error(
                'Error loading batch accounts not on bankruptcy:',
                error
            );
        } finally {
            this.loadingBatches = false;
        }
    };

    resetAndLoad = async () => {
        this.listUpdated = false;
        this.registry.clear();
        if (!this.listId) return;
        await this.loadTracts(this.listId);
        await this.loadBatchAccountsNotOnBankruptcy();
    };

    loadTracts = async (id: string, forceLoad = false): Promise<void> => {
        this.loadBatchAccountsNotOnBankruptcy();
        this.routeOnDelete = `/bankruptcy/${id}/tracts`;
        this.loadList(id, forceLoad);
    };

    getTract = async (id: string): Promise<IBankruptcyTract | undefined> => {
        return this.getItem(id);
    };

    createTractsFromPropertyAccounts = async (
        propertyAccountIds: string[]
    ): Promise<IBankruptcyTract[]> => {
        if (!this.listId) return [];
        try {
            this.setLoading(true);
            const tracts = await tractAPI.createFromPropertyAccounts(
                propertyAccountIds,
                this.listId
            );
            if (!tracts || tracts.length === 0) {
                return [];
            }
            tracts.forEach((tract) => {
                this.setItemToRegistry(tract);
            });
            this.broadcastMessage({
                message: 'reload'
            });
            return tracts;
        } catch (error) {
            console.error(
                'Error creating tracts from property accounts:',
                error
            );
            return [];
        } finally {
            this.setLoading(false);
        }
    };

    createTract = async (
        data: IBankruptcyTractFormData
    ): Promise<IBankruptcyTract | undefined> => {
        return await this.createItem(data);
    };

    updateTract = async (
        data: IBankruptcyTractFormData,
        id: string
    ): Promise<IBankruptcyTract | undefined> => {
        return await this.updateItem(data, id);
    };

    // Detelete Methods 
    deleteTract = async (data: DeleteAPI) => {
        this.deleteItem(data);
    };

    determineCanDelete = (item: IBankruptcyTract): boolean => {
        const userPermission = userPermissionStorage.get();
        if (userPermission?.isAdmin) {
            return true;
        } else {
            // A user may delete a Tract only if it has no claims associated with it
            return !item.hasClaims
        }
    }

    determineDeleteTooltip = (item: IBankruptcyTract): string => {
         const userPermission = userPermissionStorage.get();
        if (userPermission?.isAdmin) {
            return `Delete this ${this.itemName}`;
        } else {
            if (item.hasClaims) {
                return `This ${this.itemName} cannot be deleted because it has claims associated with it. Please contact an administrator.`;
            } else {
                return `Delete this ${this.itemName}`;
            }
        }
    }

    setSortOrder = async (fromIndex: number, toIndex: number) => {
        const idList = this.tractIdList;
        const newSortArr = getNewSortOrder(fromIndex, toIndex, idList);
        if (!newSortArr) return;
        try {
            this.isUpdatingSortOrder = true;
            await tractAPI.setSortOrder({ idList: newSortArr });
            this.broadcastMessage({
                message: 'reload'
            });
            this.resetAndLoad();
        } catch (error) {
        } finally {
            this.isUpdatingSortOrder = false;
        }
    };

    mergeTracts = async (
        tractIds: string[],
        propertyDescription: string
    ): Promise<void> => {
        if (!this.listId) return;
        const tracts: IBankruptcyTract[] = tractIds.map((id) => {
            return this.registry.get(id);
        });
        const propertyAccountIds: string[] = tracts
            .map((tract) =>
                tract.propertyAccounts.map((propertyAccount) => propertyAccount)
            )
            .flat();
        this.isSplittingOrMerging = true;
        try {
            await tractAPI.mergeTracts({
                bankruptcyId: this.listId,
                propertyAccountIds,
                propertyDescription
            });
            this.broadcastMessage({
                message: 'reload'
            });

            this.resetAndLoad();
        } catch (error) {
        } finally {
            this.isSplittingOrMerging = false;
        }
    };

    mergeOptionsList(tractIds: string[]): IListOption[] {
        const tractList = this.list.filter((tract) =>
            tractIds.includes(tract.id)
        );
        if (tractList.length === 0) return [];
        const list: IListOption[] = [];
        tractList.forEach((tract: IBankruptcyTract) => {
            if (tract.propertyDescription) {
                list.push({
                    label: tract.propertyDescription,
                    value: tract.propertyDescription
                });
            }
        });
        return list;
    }

    splitTracts = async (
        tractId: string,
        propertyAccountIds: string[]
    ): Promise<void> => {
        if (!this.listId) return;
        this.isSplittingOrMerging = true;
        try {
            const reponse = await tractAPI.splitTracts({
                tractId,
                propertyAccountIds
            });
            if (reponse) {
                this.broadcastMessage({
                    message: 'reload'
                });
                this.resetAndLoad();
                this.propertyAccountStore.registry.clear();
                this.propertyAccountStore.loadAccounts(tractId);
            }
        } catch (error) {
        } finally {
            this.isSplittingOrMerging = false;
        }
    };

    toggleIsActive = async (id: string) => {
        const tract = this.registry.get(id);
        const updatedStatus = tract?.isActive ? false : true;
        if (tract) {
            tract.isActive = updatedStatus;
            this.setItemToRegistry(tract);
            try {
                this.isUpdatingSortOrder = true;
                const updated = await tractAPI.setIsActive({
                    id,
                    isActive: updatedStatus,
                    tract
                });
                // Updating the Tract status affects all the other Tracts order priorities
                // We have to reload the list
                this.broadcastMessage({
                    message: 'reload',
                    id
                });

                this.resetAndLoad();
                return updated;
            } catch (error) {
            } finally {
                this.isUpdatingSortOrder = false;
            }
        }
    };

    setGridView = (view: IUserGridView) => {
        this.gridView = view;
        tractGridViewStorage.set(view);
        this.broadcastMessage({
            message: 'gridView',
            data: {
                view
            }
        });
    };

    /**
     * Tract Priority Sort Methods
     */
    orderTracts = async (sort: {
        SortOrder: 'accountnumber' | 'assessedname' | 'totaldue';
        OrderDirection: 'ascending' | 'descending';
        Id: string; // bankruptcy case iid
    }) => {
        try {
            this.isUpdatingSortOrder = true;
            const newTractList = await tractAPI.orderTracts({
                SortOrder: sort.SortOrder,
                OrderDirection: sort.OrderDirection,
                Id: sort.Id
            });
            if (newTractList) {
                this.broadcastMessage({
                    message: 'reload'
                });
                this.registry.clear();
                newTractList.forEach((tract: IBankruptcyTract) => {
                    this.registry.set(tract.id, tract);
                });
                this.listUpdated = true;
            }
        } catch (error) {
            console.error('Error ordering tracts:', error);
        } finally {
            this.isUpdatingSortOrder = false;
        }
    };

    setAccountNumberAscending = () => {
        const Id = this.listId;
        if (!Id) return;
        const OrderDirection = 'ascending';
        const SortOrder = 'accountnumber';
        this.orderTracts({ SortOrder, OrderDirection, Id });
    };
    setAccountNumberDescending = () => {
        const Id = this.listId;
        if (!Id) return;
        const OrderDirection = 'descending';
        const SortOrder = 'accountnumber';
        this.orderTracts({ SortOrder, OrderDirection, Id });
    };
    setAssessedNameAscending = () => {
        const Id = this.listId;
        if (!Id) return;
        const OrderDirection = 'ascending';
        const SortOrder = 'assessedname';
        this.orderTracts({ SortOrder, OrderDirection, Id });
    };
    setAssessedNameDescending = () => {
        const Id = this.listId;
        if (!Id) return;
        const OrderDirection = 'descending';
        const SortOrder = 'assessedname';
        this.orderTracts({ SortOrder, OrderDirection, Id });
    };
    setTotalDueAscending = () => {
        const Id = this.listId;
        if (!Id) return;
        const OrderDirection = 'ascending';
        const SortOrder = 'totaldue';
        this.orderTracts({ SortOrder, OrderDirection, Id });
    };
    setTotalDueDescending = () => {
        const Id = this.listId;
        if (!Id) return;
        const OrderDirection = 'descending';
        const SortOrder = 'totaldue';
        this.orderTracts({ SortOrder, OrderDirection, Id });
    };
}
