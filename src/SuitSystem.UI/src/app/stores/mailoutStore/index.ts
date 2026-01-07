import { createContext, useContext } from 'react';
import LetterTemplateStore from './letterTemplateStore';
import JurisdictionDefaultStore from './jurisdictionDefaultStore';
import WorkOrderStore from './workOrderStore';
import CommonStore from './commonStore';
import JurisdictionLetterStore from './jurisdictionLetterStore';
import { RootStore, rootStore } from '../store';
import WorkOrderFileStore from './fileStore';
interface Store {
    letterTemplateStore: LetterTemplateStore;
    jurisdictionDefaultStore: JurisdictionDefaultStore;
    jurisdictionLetterStore: JurisdictionLetterStore;
    workOrderStore: WorkOrderStore;
    fileStore: WorkOrderFileStore;
    commonStore: CommonStore;
}
export class RootMailoutStoreStore implements Store {
    letterTemplateStore: LetterTemplateStore;
    jurisdictionDefaultStore: JurisdictionDefaultStore;
    jurisdictionLetterStore: JurisdictionLetterStore;
    workOrderStore: WorkOrderStore;
    fileStore: WorkOrderFileStore;
    commonStore: CommonStore;

    constructor(rootStore: RootStore) {
        console.log('RootMailoutStoreStore constructor called');
        const isAdmin = rootStore.userStore.effectivePermissions.isAdmin;
        this.letterTemplateStore = new LetterTemplateStore(isAdmin, this);
        this.jurisdictionDefaultStore = new JurisdictionDefaultStore(isAdmin, this);
        this.jurisdictionLetterStore = new JurisdictionLetterStore(
            this.letterTemplateStore,
            this.jurisdictionDefaultStore,
            isAdmin
        );
        this.commonStore = new CommonStore();
        this.workOrderStore = new WorkOrderStore(
            this.commonStore,
            this.letterTemplateStore,
            this.jurisdictionDefaultStore,
            isAdmin
        );
        this.fileStore = new WorkOrderFileStore(isAdmin);
    }
}
export const rootMailoutStore = new RootMailoutStoreStore(rootStore);

export const StoreContext = createContext(rootMailoutStore);

export function useMailoutStore() {
    return useContext(StoreContext);
}
