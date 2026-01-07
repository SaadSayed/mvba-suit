import { createContext, useContext } from 'react';
import BankruptcyCaseHistoryStore from './history';
import BankruptcyParticipantStore from './participant';
import { RootStore, rootStore } from '../store';
import { bankruptcyPermissions } from '../../../components/layout/Menu/ReferenceMenu/permissions';
import BankruptcyAttorneyStore from './attorney';
import DebtorOtherBusinessNamesStore from './debtorOtherBusinessNames';
import BankruptcyTractStore from './tract';
import BankruptcyPropertyAccountStore from './propertyAccounts';
import BankruptcyClaimantStore from './claimant';
import BankruptcyCaseDetailsStore from './caseDetails';
import MVBAAttorneyStore from '../attorneyMVBA';
import DocumentGenerationStore from './documentGeneration';
import BankruptcyClaimStore from './claims';
import BankruptcyLinkedSuitsStore from './linkedSuits';
import BankruptcyFileStore from './files';
import BankruptcyCommentStore from '../commentStore';
import BankruptcySearchStore from './search';
import BankruptcySearchPropertyAccountsStore from './searchPropertyAccounts';

interface Store {
    bankruptcyCaseHistoryStore: BankruptcyCaseHistoryStore;
    caseDetailsStore: BankruptcyCaseDetailsStore;
    participantStore: BankruptcyParticipantStore;
    attorneyStore: BankruptcyAttorneyStore;
    claimantStore: BankruptcyClaimantStore;
    debtorsOtherBusinessNamesStore: DebtorOtherBusinessNamesStore
    tractStore: BankruptcyTractStore;
    propertyAccountStore: BankruptcyPropertyAccountStore;
    mvbaAttorneyStore: MVBAAttorneyStore;
    documentGenerationStore: DocumentGenerationStore;
    claimStore: BankruptcyClaimStore;
    linkedSuitsStore: BankruptcyLinkedSuitsStore
    fileStore: BankruptcyFileStore;
    searchStore: BankruptcySearchStore;
    searchPropertyAccountsStore: BankruptcySearchPropertyAccountsStore;
}

export class BankruptcyRootStore implements Store {
    bankruptcyCaseHistoryStore: BankruptcyCaseHistoryStore;
    caseDetailsStore: BankruptcyCaseDetailsStore;
    participantStore: BankruptcyParticipantStore;
    attorneyStore: BankruptcyAttorneyStore;
    debtorsOtherBusinessNamesStore: DebtorOtherBusinessNamesStore;
    tractStore: BankruptcyTractStore;
    propertyAccountStore: BankruptcyPropertyAccountStore;
    claimantStore: BankruptcyClaimantStore;
    mvbaAttorneyStore: MVBAAttorneyStore;
    documentGenerationStore: DocumentGenerationStore;
    claimStore: BankruptcyClaimStore;
    linkedSuitsStore: BankruptcyLinkedSuitsStore;
    fileStore: BankruptcyFileStore;
    searchStore: BankruptcySearchStore;
    searchPropertyAccountsStore: BankruptcySearchPropertyAccountsStore;

    constructor(rootStore: RootStore) {
        const permissions = rootStore.userStore.effectivePermissions;
        const editPermissions = bankruptcyPermissions(permissions);
        this.bankruptcyCaseHistoryStore = new BankruptcyCaseHistoryStore(editPermissions, this);
        this.debtorsOtherBusinessNamesStore = new DebtorOtherBusinessNamesStore(editPermissions);
        this.caseDetailsStore = new BankruptcyCaseDetailsStore(editPermissions, this, new BankruptcyCommentStore());
        this.participantStore = new BankruptcyParticipantStore(editPermissions, this.debtorsOtherBusinessNamesStore, this);
        this.attorneyStore = new BankruptcyAttorneyStore(editPermissions, this);
        this.propertyAccountStore = new BankruptcyPropertyAccountStore(editPermissions, this);
        this.tractStore = new BankruptcyTractStore(editPermissions, this);
        this.claimantStore = new BankruptcyClaimantStore(editPermissions, this);
        this.mvbaAttorneyStore = new MVBAAttorneyStore();
        this.documentGenerationStore = new DocumentGenerationStore(this);
        this.claimStore = new BankruptcyClaimStore();
        this.linkedSuitsStore = new BankruptcyLinkedSuitsStore(editPermissions, this.participantStore, this.caseDetailsStore, this.bankruptcyCaseHistoryStore);
        this.fileStore = new BankruptcyFileStore(editPermissions);
        this.searchStore = new BankruptcySearchStore();
        this.searchPropertyAccountsStore = new BankruptcySearchPropertyAccountsStore(this.caseDetailsStore);
    }
}

export const bankruptcyRootStore = new BankruptcyRootStore(rootStore);
export const StoreContext = createContext(bankruptcyRootStore);

export function useBankruptcyCaseStore() {
    return useContext(StoreContext);
}
