import makeAutoObservable from 'mobx-store-inheritance';
import { addAbstractStore } from '../../abstractStores/AbstractStore';
import { subscribeToBroadcastChannel } from '../../abstractStores/channels';
import { DeleteAPI } from '../../abstractStores/interfaces';
import caseDetailAPI from '../../../api/bankruptcy/case';
import linkedSuitsAPI from '../../../api/bankruptcy/linkSuits';
import {
    IBankruptcyCase,
    IBankruptcyCaseFormData,
    IBankruptcyCreateCaseFormData
} from '../../../../pages/Bankruptcy/CaseDetails/interfaces';
import {
    IListOption,
    IListOptionWithId
} from '../../../interfaces/IListOption';
import { CHAPTER_TYPES, STATUS_TYPES } from './constant';
import { getStatusTypes } from '../../../api/bankruptcy/case/lists/getStatusTypes';
import { getChapterTypes } from '../../../api/bankruptcy/case/lists/chapterTypes';
import { getCourtDistricts } from '../../../api/bankruptcy/case/lists/getCourtDistricts';
import { getCourtDivisions } from '../../../api/bankruptcy/case/lists/getCourtDivisions';
import { onBecomeObserved } from 'mobx';
import { BankruptcyRootStore } from '../store';
import CommentStore from '../../commentStore';

class DefineStore {
    storeName = 'BankruptcyCaseDetailsStore';
    itemName = 'bankruptcy case details';
    broadcastChannel = new BroadcastChannel('bankruptcyCaseDetails');
    routeOnDelete = '/bankruptcy/:id';
    registry = new Map<string, IBankruptcyCase>();
    loadListAPI = () => Promise.resolve();
    getItemAPI = caseDetailAPI.getCase;
    createItemAPI = caseDetailAPI.createCase; // caseDetailAPI.createCase;
    updateItemAPI = caseDetailAPI.updateCase;
    deleteItemAPI = () => Promise.resolve(); // caseDetailAPI.deleteCase;
}

export default class BankruptcyCaseDetailsStore extends addAbstractStore(
    DefineStore
) {
    statusTypes: IListOption[] = [];
    chapterTypes: IListOption[] = [];
    linkedSuits: IListOptionWithId[] = [];
    linkedSuitsUpdated: boolean = false;
    courtDistrictRegistry: Map<string, IListOption[]> = new Map();
    courtDivisionRegistry: Map<string, IListOption[]> = new Map();
    loadingLastAction = false;
    bankruptcyCaseId: string = '';
    rootStore: BankruptcyRootStore;
    isUpdatingTaxes: boolean = false;
    commentStore: CommentStore;

    constructor(editPermissions: boolean, rootStore: BankruptcyRootStore, commentStore: CommentStore) {
        super();
        this.setEditPermission(editPermissions);
        makeAutoObservable(this);
        this.rootStore = rootStore;
        this.commentStore = commentStore;
        subscribeToBroadcastChannel<IBankruptcyCaseFormData>(this);
        onBecomeObserved(this, 'statusTypes', this.loadStatusTypes);
        onBecomeObserved(this, 'chapterTypes', this.loadChapterTypes);
    }

    getCase = async (id: string): Promise<IBankruptcyCase | undefined> => {
        this.loadLinkedSuits(id);
        this.bankruptcyCaseId = id;
        this.rootStore.participantStore.loadParticipants(id);
        this.rootStore.attorneyStore.loadAttorneys(id);
        this.rootStore.tractStore.loadTracts(id);
        this.rootStore.claimantStore.loadClaimants(id);
        this.commentStore.loadComments(`/bankruptcy/${id}`);

        return await this.getItem(id);
    };

    getCaseNumber = (id?: string): string => {
        if (!id) return '';
        const caseItem = this.registry.get(id);
        return caseItem ? caseItem.caseNumber : '';
    };

    createCase = async (
        data: IBankruptcyCreateCaseFormData
    ): Promise<IBankruptcyCase | undefined> => {
        return await this.createItem(data);
    };

    updateCase = async (
        data: IBankruptcyCaseFormData,
        id: string
    ): Promise<IBankruptcyCase | undefined> => {
        const updated =  await this.updateItem(data, id);
        if (updated) {
            this.rootStore.bankruptcyCaseHistoryStore.loadHistory(id, true);
        }
        return updated;
    };

    deleteCase = async (data: DeleteAPI) => {
        // TODO: update this method
        // https://github.com/mvbalaw/mvba-suit/issues/612
        this.deleteItem(data);
    };

    sendLastAction = async (bankruptcyCaseId: string): Promise<void> => {
        try {
            this.loadingLastAction = true;
            await caseDetailAPI.sendLastAction(bankruptcyCaseId);
        } catch (error) {
        } finally {
            this.loadingLastAction = false;
        }
    };

    // Lists
    loadStatusTypes = async () => {
        if (this.statusTypes.length > 0) {
            return;
        }
        try {
            const statusTypeResponse = await getStatusTypes();
            if (statusTypeResponse && statusTypeResponse.length > 0) {
                this.statusTypes = statusTypeResponse;
            }
        } catch (error) {
            console.error('Error loading status types:', error);
        }
    };

    loadChapterTypes = async () => {
        if (this.chapterTypes.length > 0) {
            return;
        }
        try {
            const chapterTypeResponse = await getChapterTypes();
            if (chapterTypeResponse && chapterTypeResponse.length > 0) {
                this.chapterTypes = chapterTypeResponse;
            }
        } catch (error) {
            console.error('Error loading status types:', error);
        }
    };

    loadLinkedSuits = async (
        bankruptcyCaseId: string,
        forceLoad: boolean = false
    ) => {
        if (
            this.linkedSuitsUpdated &&
            this.listId === bankruptcyCaseId &&
            !forceLoad
        ) {
            return; // Already loaded
        }
        if (!bankruptcyCaseId) {
            console.error(
                'Bankruptcy case ID is required to load linked suits'
            );
            return;
        }
        this.linkedSuits = [];
        this.linkedSuitsUpdated = false;
        this.setListId(bankruptcyCaseId);

        try {
            this.setLoading(true);
            const response = await linkedSuitsAPI.list(bankruptcyCaseId);

            if (response && response.length > 0) {
                this.linkedSuits = response;
            }
        } catch (error) {
            console.error('Error loading linked suits:', error);
        } finally {
            this.linkedSuitsUpdated = true;
            this.setLoading(false);
        }
    };

    getCourtDistrictsList = async (stateId: string): Promise<IListOption[]> => {
        if (this.courtDistrictRegistry.has(stateId)) {
            return this.courtDistrictRegistry.get(stateId) || [];
        }

        try {
            const courtDistrictsResponse = await getCourtDistricts(stateId);
            if (courtDistrictsResponse && courtDistrictsResponse.length > 0) {
                this.courtDistrictRegistry.set(stateId, courtDistrictsResponse);
                return courtDistrictsResponse;
            }
        } catch (error) {
            console.error('Error loading court districts:', error);
        }
        return [];
    };

    getCourtDivisionsList = async (
        stateId: string,
        districtId: string
    ): Promise<IListOption[]> => {
        const key = `${stateId}-${districtId}`;
        if (this.courtDivisionRegistry.has(key)) {
            return this.courtDivisionRegistry.get(key) || [];
        }

        try {
            const courtDivisionsResponse = await getCourtDivisions(
                stateId,
                districtId
            );
            if (courtDivisionsResponse && courtDivisionsResponse.length > 0) {
                this.courtDivisionRegistry.set(key, courtDivisionsResponse);
                return courtDivisionsResponse;
            }
        } catch (error) {
            console.error('Error loading court divisions:', error);
        }
        return [];
    };

    pacerSummaryToCase = async (
        pacerSummary: string
    ): Promise<IBankruptcyCase | undefined> => {
        try {
            this.setLoading(true);
            const response =
                await caseDetailAPI.pacerSummaryToCase(pacerSummary);
            if (response) {
                return response;
            }
        } catch (error) {
            console.error('Error converting PACER summary to case:', error);
        } finally {
            this.setLoading(false);
        }
        return undefined;
    };

    showTaxes = async () => {
        return await caseDetailAPI.showTaxes(this.bankruptcyCaseId);
    };

    updateTaxes = async (taxRecordIds: string[]) => {
        this.isUpdatingTaxes = true;
        const updated =  await caseDetailAPI.updateTaxes({
            bankruptcyCaseId: this.bankruptcyCaseId,
            taxRecordIds
        });
        this.isUpdatingTaxes = false;
        return updated;
    };
}
