import { makeAutoObservable, onBecomeObserved, toJS } from 'mobx';
import mailoutAPI from '../../api/mailout';

import Debug from 'debug';
import {
    IWorkOrder,
    IWorkOrderData
} from '../../../pages/Mailouts/WorkOrders/WorkOrderTemplate/interface';
import { IWorkOrderListItem } from '../../../pages/Mailouts/WorkOrders/List/interfaces';
import { IWorkOrderFile } from '../../interfaces/IFile';
import { IPagination } from '../pagination';
import {
    paginationStorage,
    storage,
    workOrderHistoryStorage
} from '../storage/storage';
import { isWorkOrder } from './typeGaurds';
import { IWorkOrderSearch, SortByParams } from './interfaces';
import {
    IFileEditFormData,
    IFileUploadFormData
} from '../../../pages/Mailouts/WorkOrders/Files/Upload/interface';
import { IGenerateMassmailFormData } from '../../../pages/Mailouts/WorkOrders/GenerateMassmail/interfaces';
import { ISearchFormData } from '../../../pages/Mailouts/WorkOrders/List/Filter/SearchForm';
import { IWorkOrderEvent } from '../../../pages/Mailouts/WorkOrders/RunHistory/interface';
import { findLabelGivenValue } from '../../utilities/listOption/findListOption';
import CommonStore from './commonStore';
import LetterTemplateStore from './letterTemplateStore';
import { deleteWorkOrderEvent } from '../../api/mailout/workOrders/deleteWorkOrderEvent';
import { createWorkOrderTabTitle } from '../../../pages/Mailouts/WorkOrders/WorkOrderTemplate/utils';
import JurisdictionDefaultStore from './jurisdictionDefaultStore';
import { WorkOrderFilterRequestModel } from '../../../TypeScript/WorkOrderFilterRequestModel';
import { itemIdGuard } from '../utils';
import { IBroadcastChannel } from '../../interfaces/IBroadcastChannel';
import { subscribeToWorkOrderBroadcastChannel } from './channels';
import { AlertType } from '../../interfaces/AlertType';
import { IListOption } from '../../interfaces/IListOption';
const log = Debug('app:stores:MassMailingStore');

export default class WorkOrderStore {
    workOrdereRegistry = new Map<string, IWorkOrder | IWorkOrderListItem>();
    fileListRegistry = new Map<string, IWorkOrderFile[]>();
    workOrderEventResistry = new Map<string, IWorkOrderEvent>();
    loading = false;
    updating = false;
    isGeneratingFile = false;
    lastUpdated = new Date().toISOString();
    pagination: IPagination = {
        currentPage: 1,
        totalPages: 1,
        itemsPerPage: paginationStorage.get().pageSize,
        totalItems: 0
    };
    paginationHistory = new Map<number, string[]>();
    workOrderSearch: IWorkOrderSearch = {
        searchTerm: '',
        sortBy: '',
        orderByDescending: true,
        filter: {
            status: '',
            jurisdictions: [],
            letterTemplates: [],
            months: [],
            years: []
        }
    };
    commonStore;
    letterTemplateStore: LetterTemplateStore;
    jurisdictionDefaultStore: JurisdictionDefaultStore;
    storeName = 'WorkOrderStore';
    broadcastChannel = new BroadcastChannel(this.storeName);
    listId: string | null = null;
    massMailFileFormatList: IListOption[] = [];

    constructor(
        commonStore: CommonStore,
        letterTemplateStore: LetterTemplateStore,
        jurisdictionDefaultStore: JurisdictionDefaultStore,
        isAdmin: boolean
    ) {
        if (isAdmin) {
            makeAutoObservable(this);
            onBecomeObserved(this, 'WorkOrderList', this.loadWorkOrderList);
            subscribeToWorkOrderBroadcastChannel<IWorkOrderData>(this);
            this.loadMassMailFieleFormatList();
        }
        this.commonStore = commonStore;
        this.letterTemplateStore = letterTemplateStore;
        this.jurisdictionDefaultStore = jurisdictionDefaultStore;
    }

    get WorkOrderList(): IWorkOrderListItem[] {
        log('get WorkOrderList for page: ', this.pagination.currentPage);
        const idList = this.paginationHistory.get(this.pagination.currentPage);
        if (idList && this.isUpdated) {
            return idList.map((id) =>
                this.workOrdereRegistry.get(id)
            ) as IWorkOrderListItem[];
        } else {
            this.loadWorkOrderList();
            return [];
        }
    }

    get isUpdating() {
        return this.updating;
    }

    get isLoading() {
        return this.loading;
    }

    get workOrderFilter() {
        return toJS(this.workOrderSearch.filter);
    }

    get isUpdated() {
        const lastUpdated = storage.get(this.storeName);
        return lastUpdated === this.lastUpdated;
    }

    broadcastMessage = (msg: IBroadcastChannel<any>) => {
        this.broadcastChannel.postMessage({
            message: msg.message,
            data: msg.data,
            id: msg.id,
            routeOnDelete: msg.routeOnDelete
        });
    };

    setLastUpdated = () => {
        const date = new Date().toISOString();
        this.lastUpdated = date;
        storage.set(this.storeName, date);
    };

    setListId = (id: string | null) => {
        this.listId = id;
    }

    // Work Ordor lists 
    loadMassMailFieleFormatList = async () => {
        try {
            const list = await mailoutAPI.getMassMailFileFormatTypes();
            this.massMailFileFormatList = list;
        } catch (error) {
            log(error);
        }
    }

    getWorkOrderById = async (id: string): Promise<IWorkOrder | undefined> => {
        const workOrder = await this.loadWorkOrder(id);
        this.setListId(id);
        // Update Work Order Search History
        if (workOrder) {
            workOrderHistoryStorage.set(id, createWorkOrderTabTitle(workOrder));

        }
        return toJS(workOrder);
    };

    loadWorkOrder = async (id: string): Promise<IWorkOrder | undefined> => {
        this.setLoading(true);
        const workOrder = this.getWorkOrder(id);
        if (isWorkOrder(workOrder)) {
            this.setLoading(false);
            return workOrder;
        } else {
            try {
                const workOrder = await mailoutAPI.getWorkOrder(id);
                if (isWorkOrder(workOrder)) {
                    this.setWorkOrder(workOrder);
                    this.setLoading(false);
                    return workOrder;
                }
                this.setLoading(false);
            } catch (error) {
                this.setLoading(false);
            }
        }
    };

    loadWorkOrderList = async () => {
        this.setLoadingState(true);
        const filter: WorkOrderFilterRequestModel = {
            StatusId: this.workOrderFilter.status,
            JurisdictionKeys: this.workOrderSearch.filter.jurisdictions.map(
                (item) => item.value
            ),
            LetterTemplateIds: this.workOrderSearch.filter.letterTemplates.map(
                (item) => item.value
            ),
            Months: this.workOrderSearch.filter.months.map(
                (item) => item.value
            ),
            Years: this.workOrderSearch.filter.years.map((item) => item.value)
        };

        try {
            const result = await mailoutAPI.workOrderSearch({
                PageNumber: this.pagination.currentPage,
                ItemsPerPage: this.pagination.itemsPerPage,
                SearchTerm: this.workOrderSearch.searchTerm,
                SortBy: this.workOrderSearch.sortBy,
                OrderByDescending: this.workOrderSearch.orderByDescending,
                Filter: filter
            });
            if (!result) {
                this.setLoadingState(false);
                return;
            }
            const idListPerPage: string[] = [];
            result.data.forEach((workOrder) => {
                this.setWorkOrder(workOrder);
                idListPerPage.push(workOrder.id);
            });
            this.setPagination(result.pagination);
            this.setPaginationHistory(
                this.pagination.currentPage,
                idListPerPage
            );

            this.fetchNextPage();
            // return result.data;
        } catch (error) {
            log(error);
        } finally {
            this.setLoadingState(false);
        }
    };

    fetchNextPage = async (): Promise<void> => {
        /**
         * Pre-Fetch next page if there is one.
         */
        if (this.pagination.currentPage < this.pagination.totalPages) {
            const nextPage = this.pagination.currentPage + 1;
            const nextPageIdList = this.paginationHistory.get(nextPage);

            // If the next page is not already in the history, fetch it.
            if (!nextPageIdList) {
                const nextResponse = await mailoutAPI.workOrderSearch({
                    PageNumber: nextPage,
                    ItemsPerPage: this.pagination.itemsPerPage,
                    SearchTerm: this.workOrderSearch.searchTerm,
                    SortBy: this.workOrderSearch.sortBy,
                    OrderByDescending: this.workOrderSearch.orderByDescending,
                    Filter: {
                        StatusId: this.workOrderFilter.status,
                        JurisdictionKeys:
                            this.workOrderSearch.filter.jurisdictions.map(
                                (item) => item.value
                            ),
                        LetterTemplateIds:
                            this.workOrderSearch.filter.letterTemplates.map(
                                (item) => item.value
                            ),
                        Months: this.workOrderSearch.filter.months.map(
                            (item) => item.value
                        ),
                        Years: this.workOrderSearch.filter.years.map(
                            (item) => item.value
                        )
                    }
                });
                const idListPerPage: string[] = [];
                nextResponse.data.forEach((record) => {
                    this.setWorkOrder(record);
                    idListPerPage.push(record.id);
                });
                this.setPaginationHistory(nextPage, idListPerPage);
            }
        }
    };

    getWorkOrderEvent = async (
        workOrderEventId: string
    ): Promise<IWorkOrderEvent | undefined> => {
        this.loading = true;
        const event = this.getWorkOrderEventFromRegistry(workOrderEventId);
        if (event) {
            this.loading = false;
            return event;
        }
        try {
            this.commonStore.loadHoldsList();
            let updatedEvent =
                await mailoutAPI.getWorkOrderEvent(workOrderEventId);
            // update the holds lists
            const holdsList = updatedEvent.holds.map((value) =>
                findLabelGivenValue(value, this.commonStore.holdsList)
            );
            const propertyTypeList = updatedEvent.propertyTypes;

            const letterTemplateName = findLabelGivenValue(
                updatedEvent.letterTemplate,
                this.letterTemplateStore.letterList
            );
            updatedEvent.holds = holdsList;
            updatedEvent.propertyTypes = propertyTypeList;
            updatedEvent.letterTemplate = letterTemplateName;

            this.setWorkOrderEventToRegistery(updatedEvent);
            this.loading = false;
            return updatedEvent;
        } catch (error) {
            this.loading = false;
            log(error);
        }
    };

    deleteWorkOrderEvent = async ({
        workOrderEventId,
        workOrderId
    }: {
        workOrderEventId: string;
        workOrderId: string;
    }) => {
        this.setUpdating(true);
        try {
            await deleteWorkOrderEvent(workOrderEventId);
            this.workOrderEventResistry.delete(workOrderEventId);
            // We need to fetch an updated work order since the events are on that object.
            this.workOrdereRegistry.delete(workOrderId);
            const workOrder = await this.loadWorkOrder(workOrderId);
            this.setUpdating(false);
        } catch (error) {
            this.setUpdating(false);
            log(error);
        }
    };

    generateWorkOrderEventDocument = async ({
        workOrderId,
        workOrderEventId
    }: {
        workOrderId: string;
        workOrderEventId: string;
    }) => {
        try {
            this.setFileGeneratingState(true);
            // routeInfo is not used by the store.
            const routInfo =
                await mailoutAPI.generateWorkOrderEventDocument(
                    workOrderEventId
                );
            // At this point we'll assume if the object is defined we'll load the work order.
            if (routInfo) {
                this.loadWorkOrder(workOrderId);
            }
        } catch (error) {
            log(error);
        } finally {
            this.setFileGeneratingState(false);
        }
    };

    /**
     * Work Order Search Methods
     */
    setSearchTerm = (term: string) => {
        this.workOrderSearch.searchTerm = term;
        this.resetPagination();
        this.loadWorkOrderList();
    };

    setSortBy(sortBy: SortByParams) {
        if (this.workOrderSearch.sortBy === sortBy) {
            this.workOrderSearch.orderByDescending =
                !this.workOrderSearch.orderByDescending;
        } else {
            this.workOrderSearch.sortBy = sortBy;
            this.workOrderSearch.orderByDescending = true;
        }
        this.resetPagination();
        this.workOrdereRegistry.clear();
        this.loadWorkOrderList();
    }

    toggleAscending = () => {
        this.workOrderSearch.orderByDescending =
            !this.workOrderSearch.orderByDescending;
        this.resetPagination();
        this.loadWorkOrderList();
    };

    resetSearch = () => {
        this.workOrderSearch.sortBy = '';
        this.workOrderSearch.searchTerm = '';
        this.workOrderSearch.orderByDescending = true;
        this.workOrderSearch.filter = {
            status: '',
            jurisdictions: [],
            letterTemplates: [],
            months: [],
            years: []
        };
        this.workOrdereRegistry.clear();
        this.resetPagination();
        this.loadWorkOrderList();
    };

    resetPagination = () => {
        this.paginationHistory.clear();
        this.setPagination({
            currentPage: 1,
            totalPages: 1,
            itemsPerPage: paginationStorage.get().pageSize,
            totalItems: 0
        });
    };

    setPageNumber = (page: number) => {
        const history = this.paginationHistory.get(page);
        if (history) {
            this.setPagination({
                currentPage: page,
                totalPages: this.pagination.totalPages,
                itemsPerPage: this.pagination.itemsPerPage,
                totalItems: this.pagination.totalItems
            });
            this.fetchNextPage();
        } else {
            this.setPagination({
                currentPage: page,
                totalPages: this.pagination.totalPages,
                itemsPerPage: this.pagination.itemsPerPage,
                totalItems: this.pagination.totalItems
            });
            this.loadWorkOrderList();
        }
    };

    setPagination = (pagination: IPagination) => {
        this.pagination = pagination;
    };

    setPaginationHistory = (page: number, idList: string[]) => {
        this.paginationHistory.set(page, idList);
    };

    setSearchFilter = (data: ISearchFormData) => {
        this.workOrderSearch.filter = {
            status: data.Status ?? '',
            jurisdictions: data.Jurisdiction,
            letterTemplates: data.LetterTemplate,
            months: data.Month,
            years: data.Year
        };

        this.loadWorkOrderList();
    };

    updateWorkOrder = async (id: string, workOrderData: IWorkOrderData) => {
        this.setUpdating(true);
        try {
            const updated = await mailoutAPI.updateWorkOrder(id, workOrderData);
            if (updated) {
                this.resetWorkOrderList();
                this.setWorkOrder(updated);
            }
            this.broadcastMessage({
                message: 'update',
                data: workOrderData,
                id
            });

            return updated;
        } catch (error) {
        } finally {
            this.setUpdating(false);
        }
    };

    createWorkOrder = async (jurisdictionLetterDefaultId: string) => {
        try {
            const workOrder = await mailoutAPI.createWorkOrder(
                jurisdictionLetterDefaultId
            );
            if (workOrder) {
                this.setWorkOrder(workOrder);
                this.broadcastMessage({
                    message: 'create',
                    data: workOrder,
                    id: workOrder.id
                });
                this.resetWorkOrderList();
            }
            return workOrder;
        } catch (error) {
            this.setUpdating(false);
        }
    };

    deleteWorkOrder = async (id: string) => {
        // When a work order is removed from the list we have to clear the entire registry
        // and pagination history or else we will have stale data.
        try {
            this.setLoading(true);
            await mailoutAPI.deleteWorkOrder(id);
            this.broadcastMessage({
                message: 'delete',
                id,
                routeOnDelete: '/mailouts/work-orders'
            });
            this.resetWorkOrderList();
            this.setLoading(false);
        } catch (error) {
            log(error);
        }
    };

    generateMassmail = async ({
        workOrderId,
        data
    }: {
        workOrderId: string;
        data: IGenerateMassmailFormData;
    }) => {
        this.setUpdating(true);
        try {
            const alert = await mailoutAPI.generateMassmail(workOrderId, data);
            if (alert?.Type === AlertType.Success) {
                this.resetWorkOrderList();
                this.loadWorkOrder(workOrderId);
            }
            this.setUpdating(false);
            return alert;
        } catch (error) {
            this.setUpdating(false);
        }
    };

    private resetWorkOrderList = () => {
        this.workOrdereRegistry.clear();
        this.paginationHistory.clear();
        this.resetPagination();
        this.loadWorkOrderList();
    };

    private setFileGeneratingState = (generating: boolean) => {
        this.isGeneratingFile = generating;
    };

    private setLoadingState = (loading: boolean) => {
        this.loading = loading;
    };

    private setWorkOrder = (workOrder: IWorkOrder | IWorkOrderListItem) => {
        itemIdGuard(workOrder);
        const currentWorkOrder =this.workOrdereRegistry.get(workOrder.id)
        if (currentWorkOrder) {
            // merge the existing work order with the new one.
            workOrder = { ...currentWorkOrder, ...workOrder };
        }
        this.workOrdereRegistry.set(workOrder.id, workOrder);
        this.setLastUpdated();
    };

    private getWorkOrder = (id: string) => {
        return this.workOrdereRegistry.get(id);
    };

    private setWorkOrderEventToRegistery = (event: IWorkOrderEvent) => {
        this.workOrderEventResistry.set(event.id, event);
        this.setLastUpdated();
    };

    private getWorkOrderEventFromRegistry = (id: string) => {
        return this.workOrderEventResistry.get(id);
    };
    private setLoading = (loading: boolean) => {
        this.loading = loading;
    };

    private setUpdating = (updating: boolean) => {
        this.updating = updating;
    };
}
