import makeAutoObservable from 'mobx-store-inheritance';
import { addAbstractStore } from '../../abstractStores/AbstractStore';
import participantAPI from '../../../api/bankruptcy/participant';
import { subscribeToBroadcastChannel } from '../../abstractStores/channels';
import { DeleteAPI } from '../../abstractStores/interfaces';
import {
    IBankruptcyDebtorFormData,
    IBankruptcyParticipant,
    IBankruptcyParticipantFormData
} from '../../../../pages/Bankruptcy/Participant/interfaces';
import { IListOption } from '../../../interfaces/IListOption';
import { alertToast } from '../../../api/configuration/alertToast';
import { AlertType } from '../../../interfaces/AlertType';
import { Alert } from '../../../../TypeScript/Alert';
import DebtorOtherBusinessNamesStore from '../debtorOtherBusinessNames';
import { participantGridViewStorage } from '../storage/userViewSettings';
import { IUserGridView } from '../../interfaces';
import { truncateString } from '../../../utilities/text/truncateString';
import { BankruptcyRootStore } from '../store';
import { isString } from '../../../utilities/types/isString';

class DefineStore {
    storeName = 'BankruptcyParticipantStore';
    itemName = 'bankruptcy case participant';
    broadcastChannel = new BroadcastChannel('bankruptcyCaseParticipant');
    routeOnDelete = '/bankruptcy';
    registry = new Map<string, IBankruptcyParticipant>();
    loadListAPI = participantAPI.getParticipantList;
    getItemAPI = participantAPI.getParticipant;
    createItemAPI = participantAPI.createParticipant;
    updateItemAPI = participantAPI.updateParticipant;
    deleteItemAPI = participantAPI.deleteParticipant;
}

const order = ['debtor', 'claims-agent', 'trustee', 'ustrustee', 'custom'];

export default class BankruptcyParticipantStore extends addAbstractStore(
    DefineStore
) {
    debtorsOtherBusinessNamesStore: DebtorOtherBusinessNamesStore;
    rootStore: BankruptcyRootStore;
    dbaSearchList: string = '';
    gridView: IUserGridView = participantGridViewStorage.get();
    constructor(
        editPermissions: boolean,
        debtorsOtherBusinessNamesStore: DebtorOtherBusinessNamesStore,
        rootStore: BankruptcyRootStore
    ) {
        super();
        this.debtorsOtherBusinessNamesStore = debtorsOtherBusinessNamesStore;
        this.rootStore = rootStore;
        this.setEditPermission(editPermissions);
        makeAutoObservable(this);
        this.setRequireListId(true);
        subscribeToBroadcastChannel<IBankruptcyParticipantFormData>(this);
    }

    get casePanelParticipantList(): IBankruptcyParticipant[] {
        // Participants show only Debtors, Claims Agent, Trustee, US Trustee
        return Array.from(this.registry.values()).filter(
            (participant: IBankruptcyParticipant) =>
                isString(participant.participantType.value) &&
                (participant.participantType.value === 'debtor' ||
                    participant.participantType.value === 'claims-agent' ||
                    participant.participantType.value === 'trustee' ||
                    participant.participantType.value === 'ustrustee')
        ).sort((a, b) => {
            return (
                order.indexOf(a?.participantType?.value) -
                order.indexOf(b?.participantType?.value)
            );
        });
    }

    get participantList(): IBankruptcyParticipant[] {
        /**
         * Participants have a very specific order based on their type.
         * https://github.com/mvbalaw/mvba-suit/issues/793
         * Debtor, Claims Agent, Trustee, US Trustee, Other
         */
        return Array.from(this.registry.values()).sort((a, b) => {
            return (
                order.indexOf(a?.participantType?.value) -
                order.indexOf(b?.participantType?.value)
            );
        });
    }

    get otherParticipantList(): IBankruptcyParticipant[] {
        if (this.registry.size === 0) return [];
        return Array.from(this.registry.values()).filter(
            (participant: IBankruptcyParticipant) =>
                participant?.participantType?.value === 'custom'
        );
    }

    get claimAgentList(): IBankruptcyParticipant[] {
        if (this.registry.size === 0) return [];
        return Array.from(this.registry.values()).filter(
            (participant: IBankruptcyParticipant) =>
                participant?.participantType?.value === 'claims-agent'
        );
    }

    get debtorList(): IBankruptcyParticipant[] {
        if (this.registry.size === 0) return [];
        return Array.from(this.registry.values()).filter(
            (participant: IBankruptcyParticipant) =>
                participant?.participantType?.value === 'debtor'
        );
    }

    get debtorSearchList(): string {
        return this.debtorList
            .map((debtor: IBankruptcyParticipant) => debtor.name)
            .join('\n')
            .concat(this.dbaSearchList ? `, ${this.dbaSearchList}` : '');
    }

    get getDebtorSubtitle(): string {
        const subtilte =
            this.debtorList
                .map((debtor: IBankruptcyParticipant) => debtor.name)
                .join(', ') || '';
        return truncateString(subtilte, 50);
    }

    get usTrusteeList(): IBankruptcyParticipant[] {
        return Array.from(this.registry.values()).filter(
            (participant: IBankruptcyParticipant) =>
                participant.participantType.value === 'ustrustee'
        );
    }
    get trusteeList(): IBankruptcyParticipant[] {
        return Array.from(this.registry.values()).filter(
            (participant: IBankruptcyParticipant) =>
                participant.participantType.value === 'trustee'
        );
    }

    get trusteeAndClaimAgentList(): IBankruptcyParticipant[] {
        return Array.from(this.registry.values()).filter(
            (participant: IBankruptcyParticipant) =>
                participant.participantType.value === 'trustee' ||
                participant.participantType.value === 'ustrustee' ||
                participant.participantType.value === 'claims-agent'
        );
    }

    get participantListOptions(): IListOption[] {
        const list: IListOption[] = [];
        this.registry.forEach((participant) => {
            list.push({
                value: participant.id,
                label: participant.name
            });
        });
        return list;
    }

    loadParticipants = async (id: string, forceLoad = false): Promise<void> => {
        this.routeOnDelete = `/bankruptcy/${id}/participants`;

        const DBA =
            await this.debtorsOtherBusinessNamesStore.getDebtorOtherBusinessNames(
                id
            );
        if (DBA) {
            this.dbaSearchList = DBA.dBAs.map((dba) => dba).join('\n');
        } else {
            this.dbaSearchList = '';
        }
        await this.loadList(id, forceLoad);
    };

    getParticipant = async (
        id: string
    ): Promise<IBankruptcyParticipant | undefined> => {
        return this.getItem(id);
    };

    createParticipant = async (
        data: IBankruptcyParticipantFormData | IBankruptcyDebtorFormData
    ): Promise<IBankruptcyParticipant | undefined> => {
        if (data.ParticipantType === 'debtor') {
            return await this.createDebtor(data);
        }
        const create = await this.createItem(data);
        if (create) {
            this.rootStore.attorneyStore.loadAttorneys(
                this.listId as string,
                true
            );
        }
        return create;
    };

    updateParticipant = async (
        data: IBankruptcyParticipantFormData | IBankruptcyDebtorFormData,
        id: string
    ): Promise<IBankruptcyParticipant | undefined> => {
        if (data.ParticipantType === 'debtor') {
            const updatedDebtor = await this.updateDebtor(data, id);
            if (updatedDebtor) {
                this.rootStore.attorneyStore.loadAttorneys(
                    this.listId as string,
                    true
                );
                return updatedDebtor;
            }
        }

        const updated = await this.updateItem(data, id);
        if (updated) {
            this.rootStore.attorneyStore.loadAttorneys(
                this.listId as string,
                true
            );
            return updated;
        }
    };

    deleteParticipant = async (data: DeleteAPI) => {
        this.deleteItem(data);
        this.rootStore.attorneyStore.loadAttorneys(this.listId as string, true);
    };

    /**
     * Specific Debtor API methods for this store
     * NOTE: Debtor is a special case, as it is a participant but has different API methods
     * and validation rules.
     */
    createDebtor = async (
        data: IBankruptcyDebtorFormData
    ): Promise<IBankruptcyParticipant | undefined> => {
        const bankruptcyCaseId = this.listId;
        if (!bankruptcyCaseId) {
            throw new Error('Bankruptcy case ID is required');
        }
        this.setLoading(true);
        try {
            const newItem = await participantAPI.createDebtor(
                data,
                bankruptcyCaseId
            );
            this.setItemToRegistry(newItem);
            this.broadcastMessage({ message: 'create' });
            this.rootStore.attorneyStore.loadAttorneys(
                this.listId as string,
                true
            );
            return newItem;
        } catch (error) {
            alertToast({
                Type: AlertType.Danger,
                Text: `Failed to create ${this.itemName}`
            } as Alert);
        } finally {
            this.setLoading(false);
        }
    };

    updateDebtor = async (
        data: IBankruptcyDebtorFormData,
        id: string
    ): Promise<IBankruptcyParticipant | undefined> => {
        this.setLoading(true);
        try {
            const updatedItem = await participantAPI.updateDebtor(data, id);
            this.setItemToRegistry(updatedItem);
            this.broadcastMessage({ message: 'update', id, data });
            this.rootStore.attorneyStore.loadAttorneys(
                this.listId as string,
                true
            );
            return updatedItem;
        } catch (error) {
            alertToast({
                Type: AlertType.Danger,
                Text: `Failed to update ${this.itemName}`
            } as Alert);
        } finally {
            this.setLoading(false);
        }
    };
    setGridView = (view: IUserGridView) => {
        this.gridView = view;
        participantGridViewStorage.set(view);
        this.broadcastMessage({
            message: 'gridView',
            data: {
                view
            }
        });
    };
}
