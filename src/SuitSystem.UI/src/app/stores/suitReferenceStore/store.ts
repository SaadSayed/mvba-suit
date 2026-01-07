import { createContext, useContext } from 'react';
import ClerkStore from '../clerkStore';
import NewspaperStore from '../newspaperStore';
import CoPlaintiffStore from '../coPlaintiffStore';
import HoldStore from '../holdsStore';
import { RootStore, rootStore } from '../store';
import { referenceMenuPermissions } from '../../../components/layout/Menu/ReferenceMenu/permissions';
interface Store {
    clerkStore: ClerkStore;
    newspaperStore: NewspaperStore;
    coPlaintiffStore: CoPlaintiffStore;
    holdsStore: HoldStore;

}
export class SuitRootStore implements Store {
    clerkStore: ClerkStore;
    newspaperStore: NewspaperStore;
    coPlaintiffStore: CoPlaintiffStore;
    holdsStore: HoldStore;

    constructor(rootStore: RootStore) {
        const permissions = rootStore.userStore.effectivePermissions;
        const canEdit = referenceMenuPermissions(permissions)
        this.holdsStore = new HoldStore()
        this.clerkStore = new ClerkStore(canEdit);
        this.newspaperStore = new NewspaperStore(canEdit);
        this.coPlaintiffStore = new CoPlaintiffStore(canEdit);
    }
}
export const suitRootStore = new SuitRootStore(rootStore);

export const StoreContext = createContext(suitRootStore);

export function useSuitReferenceStore() {
    return useContext(StoreContext);
}