import makeAutoObservable from 'mobx-store-inheritance';
import { addAbstractStore } from '../../abstractStores/AbstractStore';
import claimantAPI from '../../../api/bankruptcy/claimant';
import { subscribeToBroadcastChannel } from '../../abstractStores/channels';
import { DeleteAPI } from '../../abstractStores/interfaces';
import {
    IBankruptcyClaim,
    IBankruptcyClaimant,
    IBankruptcyClaimantFormData,
    IBankruptcyClaimantFormNames
} from '../../../../pages/Bankruptcy/Claimant/interfaces';
import {
    IListOption,
    IListOptionWithId
} from '../../../interfaces/IListOption';
import { IUserGridView } from '../../interfaces';
import { claimantGridViewStorage } from '../storage/userViewSettings';
import { IJurisdiction } from '../../../../pages/Jurisdiction/interfaces';
import { getJurisdictionsList } from '../../../api/jurisdictions/getJurisdictionsList';
import { jurisdictionToPotentialClaimantJurisdiction } from './utils';
import { IPotentialClaimantJurisdiction } from './interfaces';
import { BankruptcyRootStore } from '../store';
import { isString } from '../../../utilities/types/isString';

class DefineStore {
    storeName = 'BankruptcyClaimantStore';
    itemName = 'bankruptcy case claimant';
    broadcastChannel = new BroadcastChannel('bankruptcyCaseClaimant');
    routeOnDelete = '/bankruptcy';
    registry = new Map<string, IBankruptcyClaimant>();
    loadListAPI = claimantAPI.getClaimantList;
    getItemAPI = claimantAPI.getClaimant;
    createItemAPI = claimantAPI.createClaimant;
    updateItemAPI = claimantAPI.updateClaimant;
    deleteItemAPI = claimantAPI.deleteClaimant;
}

export default class BankruptcyClaimantStore extends addAbstractStore(
    DefineStore
) {
    constructor(editPermissions: boolean, rootStore: BankruptcyRootStore) {
        super();
        this.setEditPermission(editPermissions);
        this.rootStore = rootStore;
        makeAutoObservable(this);
        this.setRequireListId(true);
        subscribeToBroadcastChannel<IBankruptcyClaimantFormData>(this);
    }
    rootStore: BankruptcyRootStore;
    jurisdictionList: IListOption[] = [];
    gridView: IUserGridView = claimantGridViewStorage.get();
    potentialClaimantJurisdictionsRegistery = new Map<
        string,
        IPotentialClaimantJurisdiction
    >();
    isFetchingJurisdictions = false;
    isCreatingClaimants = false;

    get claimantList(): IBankruptcyClaimant[] {
        // Check to see if the list id matces the BankruptcyRootStore current case id
        if (
            isString(this.rootStore.caseDetailsStore?.listId) &&
            this.listId !== this.rootStore.caseDetailsStore?.listId
        ) {
            this.setListId(this.rootStore.caseDetailsStore?.listId);
            this.loadClaimants(
                this.rootStore.caseDetailsStore?.listId as string,
                true
            );
            return [];
        }

        // sort the list by jurisdiction label
        return Array.from(this.registry.values()).sort(
            (a: IBankruptcyClaimant, b: IBankruptcyClaimant) =>
                a.jurisdiction.label.localeCompare(b.jurisdiction.label)
        );
    }

    get claimantListOptions(): IListOption[] {
        const list: IListOption[] = [];
        Array.from(this.registry.values())
            .slice()
            .sort((a: IBankruptcyClaimant, b: IBankruptcyClaimant) =>
                a.jurisdiction.label.localeCompare(b.jurisdiction.label)
            )
            .forEach((claimant: IBankruptcyClaimant) => {
                list.push({
                    value: claimant.id,
                    label: claimant.jurisdiction.label
                });
            });
        return list;
    }

    get fullClaimantListOptions(): IListOption[] {
        const list: IListOption[] = [];
        this.fullClaimantList.forEach((claimant: IBankruptcyClaimant) => {
            list.push({
                value: claimant.id,
                label: claimant.jurisdiction.label
            });
        });
        return list;
    }

    get potentialClaimantListOptions(): IListOption[] {
        const list: IListOption[] = [];
        this.potentialClaimantList.forEach((claimant: IBankruptcyClaimant) => {
            list.push({
                value: claimant.id,
                label: claimant.jurisdiction.label
            });
        });
        return list;
    }

    get fullClaimantList(): IBankruptcyClaimant[] {
        return Array.from(this.registry.values())
            .filter((claimant: IBankruptcyClaimant) => claimant.isFullClaimant)
            .sort((a: IBankruptcyClaimant, b: IBankruptcyClaimant) =>
                a.jurisdiction.label.localeCompare(b.jurisdiction.label)
            );
    }

    get fullClaimantStringList(): string {
        return this.fullClaimantList
            .map((claimant: IBankruptcyClaimant) => claimant.jurisdiction.label)
            .join(', ');
    }

    get potentialClaimantList(): IBankruptcyClaimant[] {
        return Array.from(this.registry.values())
            .filter((claimant: IBankruptcyClaimant) => !claimant.isFullClaimant)
            .sort((a: IBankruptcyClaimant, b: IBankruptcyClaimant) =>
                a.jurisdiction.label.localeCompare(b.jurisdiction.label)
            );
    }

    get possibleClaimantJurisdictions(): IListOption[] {
        const list: IListOption[] = [];

        for (let i = 0; i < this.jurisdictionList.length; i++) {
            const jurisdiction = this.jurisdictionList[i];
            if (this.fullClaimantListOptions.includes(jurisdiction)) {
                continue;
            }
            list.push({
                value: jurisdiction.value,
                label: jurisdiction.label
            });
        }

        return list;
    }

    transformJursidictionIdsToKeys(ids: string[]): string[] {
        return ids.map((id) => {
            const jurisdiction =
                this.potentialClaimantJurisdictionsRegistery.get(id);

            // If the jurisdiction is not found, return the id as is
            return jurisdiction ? jurisdiction.key : id;
        });
    }

    getPotentialClaimantJurisdictions = async (): Promise<
        IPotentialClaimantJurisdiction[]
    > => {
        if (!this.listId) {
            return [];
        }
        this.potentialClaimantJurisdictionsRegistery.clear();
        try {
            this.isFetchingJurisdictions = true;
            const [jurisdictions, claimantJurisdictions] = await Promise.all([
                getJurisdictionsList(),
                claimantAPI.getPotentialClaimantJurisdictions(this.listId)
            ]);
            // Remove jurisdictions that are already in the claimant list
            const claimants = this.claimantList;
            const removedClaimantList = jurisdictions.filter((jurisdiction) =>
                claimants.every(
                    (claimant) =>
                        claimant.jurisdiction.value !== jurisdiction.key
                )
            );
            const removePotentialJurisdictions = removedClaimantList.filter(
                (jurisdiction) =>
                    !claimantJurisdictions.some(
                        (claimantJurisdiction) =>
                            claimantJurisdiction.key === jurisdiction.key
                    )
            );
            // Convert to IPotentialClaimantJurisdiction
            // This adds a isSuggested property
            // to the jurisdiction object
            // to indicate that it is a suggested jurisdiction
            // for a potential claimant
            const jurList = removePotentialJurisdictions.map((jurisdiction) =>
                jurisdictionToPotentialClaimantJurisdiction(jurisdiction, false)
            );
            const suggestedList = claimantJurisdictions.map((jurisdiction) =>
                jurisdictionToPotentialClaimantJurisdiction(jurisdiction, true)
            );

            // Remove all inactive jurisdictions
            const fullList = [...suggestedList, ...jurList].filter(
                (jurisdiction) => !jurisdiction.inactive
            );

            fullList.forEach((jurisdiction) => {
                this.potentialClaimantJurisdictionsRegistery.set(
                    jurisdiction.id,
                    jurisdiction
                );
            });
            return fullList;
        } catch (error: any) {
            return [];
        } finally {
            this.isFetchingJurisdictions = false;
        }
    };

    loadClaimants = async (id: string, forceLoad = false): Promise<void> => {
        this.routeOnDelete = `/bankruptcy/${id}/claimants`;
        await this.loadList(id, forceLoad);
    };

    getClaimant = async (
        id: string
    ): Promise<IBankruptcyClaimant | undefined> => {
        return this.getItem(id);
    };

    createClaimants = async (
        jurisdictionIds: string[]
    ): Promise<IBankruptcyClaimant[] | undefined> => {
        // Unique Create Methods
        // https://github.com/mvbalaw/mvba-suit/issues/583#issuecomment-2767557529
        if (!this.listId) {
            return [];
        }
        const keys = this.transformJursidictionIdsToKeys(jurisdictionIds);
        try {
            this.isCreatingClaimants = true;
            const responses = await claimantAPI.createClaimant(
                this.listId,
                keys
            );

            if (responses) {
                responses.forEach((claimant: IBankruptcyClaimant) => {
                    this.registry.set(claimant.id, claimant);
                });
            }
            this.broadcastMessage({
                message: 'create',
                data: {
                    claimantList: this.claimantList
                }
            });
        } catch (error: any) {
        } finally {
            this.isCreatingClaimants = false;
        }
    };

    updateClaimant = async (
        data: IBankruptcyClaimantFormData,
        id: string
    ): Promise<IBankruptcyClaimant | undefined> => {
        return await this.updateItem(data, id);
    };

    deleteClaimant = async (data: DeleteAPI) => {
        this.deleteItem(data);
    };

    setGridView = (view: IUserGridView) => {
        this.gridView = view;
        claimantGridViewStorage.set(view);
        this.broadcastMessage({
            message: 'gridView',
            data: {
                view
            }
        });
    };
}
