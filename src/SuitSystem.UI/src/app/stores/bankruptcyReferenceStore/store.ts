import { createContext, useContext } from 'react';
import CommonBankruptcyAttorneyStore from '../commonBankruptcyAttorneyStore';
import CommonBankruptcyTrusteeStore from '../commonBankruptcyTrusteeStore';
import BankruptcyCourtStore from '../bankruptcyCourts';
import PacerNameStore from '../pacerNameStore';
import ClaimAgentStore from '../claimAgentStore';
import { RootStore, rootStore } from '../store';
import {
    bankruptcyChangeDataPermissions,
    bankruptcyPermissions
} from '../../../components/layout/Menu/ReferenceMenu/permissions';

interface Store {
    commonBankruptcyAttorneyStore: CommonBankruptcyAttorneyStore;
    commonBankruptcyTrusteeStore: CommonBankruptcyTrusteeStore;
    bankruptcyCourtStore: BankruptcyCourtStore;
    pacerNameStore: PacerNameStore;
    claimAgentStore: ClaimAgentStore;
}
export class RootReferenceStore implements Store {
    commonBankruptcyAttorneyStore: CommonBankruptcyAttorneyStore;
    commonBankruptcyTrusteeStore: CommonBankruptcyTrusteeStore;
    bankruptcyCourtStore: BankruptcyCourtStore;
    pacerNameStore: PacerNameStore;
    claimAgentStore: ClaimAgentStore;

    constructor(rootStore: RootStore) {
        // https://github.com/mvbalaw/mvba-suit/issues/546#issuecomment-2693170939
        const permissions = rootStore.userStore.effectivePermissions;
        const editPermissions = bankruptcyPermissions(permissions);

        this.commonBankruptcyTrusteeStore = new CommonBankruptcyTrusteeStore(
            editPermissions
        );
        this.commonBankruptcyAttorneyStore = new CommonBankruptcyAttorneyStore(
            editPermissions
        );
        this.claimAgentStore = new ClaimAgentStore(editPermissions);

        const lookupPermissisions =
            bankruptcyChangeDataPermissions(permissions);
        this.bankruptcyCourtStore = new BankruptcyCourtStore(
            lookupPermissisions
        );
        this.pacerNameStore = new PacerNameStore(lookupPermissisions);
    }
}
export const rootReferenceStore = new RootReferenceStore(rootStore);

export const StoreContext = createContext(rootReferenceStore);

export function useBankruptcyReferenceStore() {
    return useContext(StoreContext);
}
