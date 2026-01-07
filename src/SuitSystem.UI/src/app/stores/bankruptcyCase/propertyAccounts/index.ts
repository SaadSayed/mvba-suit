import makeAutoObservable from 'mobx-store-inheritance';
import { addAbstractStore } from '../../abstractStores/AbstractStore';
import accountAPI from '../../../api/bankruptcy/propertyAccounts';
import { subscribeToBroadcastChannel } from '../../abstractStores/channels';
import { DeleteAPI } from '../../abstractStores/interfaces';
import {
    IBankruptcyPropertyAccount,
    IBankruptcyPropertyAccountFormData,
    IBankruptcyPropertyAccountWithTaxTableFormData
} from '../../../../pages/Bankruptcy/PropertyAccount/interfaces';
import { ICalculateTaxesFormData } from '../../../../pages/Bankruptcy/PropertyAccount/Edit/forms/TaxTable/CalculateTaxes/interfaces';
import { ISubjurisdiction } from '../../../api/lists/getSubjurisdictionList';
import { BankruptcyRootStore } from '../store';
import { IEstimateTaxes } from '../../../../pages/Bankruptcy/PropertyAccount/Edit/forms/TaxTable/EstimateTaxes/interfaces';

class DefineStore {
    storeName = 'BankruptcyPropertyAccountStore';
    itemName = 'bankruptcy case property account';
    broadcastChannel = new BroadcastChannel('bankruptcyCasePropertyAccount');
    routeOnDelete = '/bankruptcy';
    registry = new Map<string, IBankruptcyPropertyAccount>();
    loadListAPI = accountAPI.getAccounList;
    getItemAPI = accountAPI.getAccount;
    createItemAPI = accountAPI.createAccount;
    updateItemAPI = accountAPI.updateAccountTaxRecords;
    deleteItemAPI = accountAPI.deleteAccount;
}

export default class BankruptcyPropertyAccountStore extends addAbstractStore(
    DefineStore
) {
    constructor(editPermissions: boolean, rootStore: BankruptcyRootStore) {
        super();
        this.setEditPermission(editPermissions);
        this.rootStore = rootStore;
        makeAutoObservable(this);
        this.setRequireListId(true);
        subscribeToBroadcastChannel<IBankruptcyPropertyAccountFormData>(this);
    }
    rootStore: BankruptcyRootStore;
    subjurisdictionRegistry = new Map<string, ISubjurisdiction[]>();
    loadingSubjurisdictionList = false;

    get accountList(): IBankruptcyPropertyAccount[] {
        return this.list;
    }

    get activeAccountList(): IBankruptcyPropertyAccount[] {
        return this.list.filter(
            (account: IBankruptcyPropertyAccount) => account.isActive
        );
    }

    get inactiveAccountList(): IBankruptcyPropertyAccount[] {
        return this.list.filter(
            (account: IBankruptcyPropertyAccount) => !account.isActive
        );
    }

    getSubjurisdictionList = async (jurisdictionId: string): Promise<ISubjurisdiction[]> => {
        if (this.subjurisdictionRegistry.has(jurisdictionId)) {
            return this.subjurisdictionRegistry.get(jurisdictionId) as ISubjurisdiction[];
        }
        try {
            this.loadingSubjurisdictionList = true;
            const list = await accountAPI.getSubjurisdictionList(jurisdictionId);
            this.subjurisdictionRegistry.set(jurisdictionId, list);
            return list;
        } catch (error) {
            console.error('Error fetching subjurisdictions:', error);
            return [];
        } finally {
            this.loadingSubjurisdictionList = false;
        }
    }

    loadAccounts = async (tractId: string): Promise<void> => {
        this.routeOnDelete= `/bankruptcy/${this.listId}/tracts/${tractId}/property-accounts`;
        await this.loadList(tractId);
    };

    getAccount = async (
        id: string
    ): Promise<IBankruptcyPropertyAccount | undefined> => {
        return this.getItem(id);
    };

    createAccount = async (
        data: IBankruptcyPropertyAccountFormData
    ): Promise<IBankruptcyPropertyAccount | undefined> => {
        this.data.isView = false;
        return await this.createItem(data);
    };

    updateAccount = async (
        data: IBankruptcyPropertyAccountFormData | IBankruptcyPropertyAccountWithTaxTableFormData,
        id: string
    ): Promise<IBankruptcyPropertyAccount | undefined> => {
        const updated = await this.updateItem(data, id);
        if (updated && updated.tractId) {
            await this.rootStore.tractStore.getTract(updated.tractId);
            return updated as IBankruptcyPropertyAccount;
        }
    };

    createTractAccountsFromPropertyAccounts = async (
        propertyAccountIds: string[],
        tractId: string
    ): Promise<IBankruptcyPropertyAccount[]> => {
       
        try {
            this.setLoading(true);
            const accounts = await accountAPI.createFromPropertyAccounts(
                propertyAccountIds,
                tractId
            );
        
            if (!accounts || accounts.length === 0) {
                return [];
            }
            accounts.forEach((tract) => {
                this.setItemToRegistry(tract);
            });
            this.broadcastMessage({
                message: 'reload'
            });
            return accounts;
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


    deleteAccount = async (data: DeleteAPI) => {
        this.deleteItem(data);
    };

    createEstimatedTaxRecords = async (
        data: IEstimateTaxes,
        propertyAccountId: string,
    ): Promise<IBankruptcyPropertyAccount | undefined> => {
        try {
            this.setLoading(true);
            const account = await accountAPI.createEstimatedTaxRecords(
                propertyAccountId,
                data.TaxYear
            );
            this.setItemToRegistry(account);
            this.broadcastMessage({
                message: 'reload',
                id: propertyAccountId
            });
            return account;
        } catch (error) {
            console.error(
                'Error creating estimated tax records:',
                error
            );
            return undefined;
        } finally {
            this.setLoading(false);
        }
    };

    calculateTaxes = async (
        data: ICalculateTaxesFormData,
        id: string
    ): Promise<IBankruptcyPropertyAccount | undefined> => {
        this.loading = true;
        try {
            const account = await accountAPI.calculateTaxes(data, id);
            this.setItemToRegistry(account);
            this.broadcastMessage({
                message: 'reload',
                id
            });
            return account;
        } catch (error) {
        } finally {
            this.loading = false;
        }
    };

    deleteTaxRecord = async (propertyAccountId: string, taxRecordId: string): Promise<void> => {
        try {
            await accountAPI.deleteTaxRecord(taxRecordId);
            // Reload the account to reflect the changes
            this.registry.delete(propertyAccountId);
            await this.getAccount(propertyAccountId);
        } catch (error) {
            console.error('Error deleting tax record:', error);
        }
    }

    deleteAllTaxRecords = async (propertyAccountId: string): Promise<void> => {
        try {
            await accountAPI.deleteAllTaxRecords(propertyAccountId);
            // Reload the account to reflect the changes
            this.registry.delete(propertyAccountId);
            await this.getAccount(propertyAccountId);
        } catch (error) {
            console.error('Error deleting all tax records:', error);
        }
    };

    deleteTaxRecordsByYear = async (propertyAccountId: string, year: string): Promise<void> => {
        try {
            await accountAPI.deleteTaxRecordsByYear(propertyAccountId, year);
            // Reload the account to reflect the changes
            this.registry.delete(propertyAccountId);
            await this.getAccount(propertyAccountId);
        } catch (error) {
            console.error('Error deleting tax records by year:', error);
        }
    };

    toggleIsActive = async (id: string) => {
        const account = this.registry.get(id);
        const updatedStatus = account?.isActive ? false : true;
        if (account) {
            try {
                const updated = await accountAPI.setIsActive({
                    id,
                    isActive: updatedStatus,
                    account
                });
                // Updating the Tract status affects all the other Tracts order priorities
                // We have to reload the list
                this.broadcastMessage({
                    message: 'reload',
                    id
                });
                this.setItemToRegistry(updated);
                return updated;
                // this.resetAndLoad();
            } catch (error) {}
        }
    };
}
