import { IBankruptcySearchPropertyAccountsFormData } from '../../../../pages/Bankruptcy/SearchPropertyAccounts/interfaces';
import { IBankruptcySearchPropertyAccounts } from '../../../api/bankruptcy/searchPropertyAccounts/interfaces';
import { IPagination } from '../../pagination';
import { paginationStorage } from '../../storage/storage';
import makeAutoObservable from 'mobx-store-inheritance';
import searchAPI from '../../../api/bankruptcy/searchPropertyAccounts';
import BankruptcyCaseDetailsStore from '../caseDetails';

export default class BankruptcySearchPropertyAccountsStore {
    searchRegistry = new Map<string, IBankruptcySearchPropertyAccounts>();
    isLoading = false;
    isUpdated = false; // Indicates if the search results have been updated
    pagination: IPagination = {
        currentPage: 1,
        totalPages: 1,
        itemsPerPage: paginationStorage.get().pageSize,
        totalItems: 0
    };
    paginationHistory = new Map<number, string[]>();
    search: IBankruptcySearchPropertyAccountsFormData = {
        Jurisdiction: '',
        Name: '',
        AccountNumber: '',
        GeoNumber: '',
        IncludeZeroDue: true
    };
    caseDetailsStore: BankruptcyCaseDetailsStore;

    constructor(caseDetailsStore: BankruptcyCaseDetailsStore) {
        this.caseDetailsStore = caseDetailsStore;
        makeAutoObservable(this);
    }

    get searchList(): IBankruptcySearchPropertyAccounts[] {
        const idList = this.paginationHistory.get(this.pagination.currentPage);
        if (idList) {
            return idList.map((id) =>
                this.searchRegistry.get(id)
            ) as IBankruptcySearchPropertyAccounts[];
        } else {
            this.loadSearch();
            return [];
        }
    }

    isReadyToSearch = (): boolean => {
        return (
            this.search.Jurisdiction !== '' ||
            this.search.Name !== '' ||
            this.search.AccountNumber !== '' ||
            this.search.GeoNumber !== ''
        );
    };

    loadSearch = async (): Promise<void> => {
        if (this.isLoading || this.isUpdated || !this.isReadyToSearch()) return;

        this.setIsLoading(true);
        try {
            const response = await searchAPI.searchPropertyAccounts({
                data: this.search,
                pageNumber: this.pagination.currentPage,
                pageSize: this.pagination.itemsPerPage,
                bankruptcyCaseId: this.caseDetailsStore.bankruptcyCaseId
            });
            if (!response || response.data.length === 0) {
                // Handle no results found
                this.resetPagination();
                this.resetSearch();
                this.setIsLoading(false);
                return;
            }
            const idListPerPage: string[] = [];
            response.data.forEach((record) => {
                this.searchRegistry.set(record.id, record);
                idListPerPage.push(record.id);
            });
            this.setPagination(response.pagination);
            this.setPaginationHistory(
                this.pagination.currentPage,
                idListPerPage
            );
            this.setIsLoading(false);
            this.fetchNextPage();
        } catch (error) {
            console.error('Error loading search:', error);
        } finally {
            this.setIsLoading(false);
            this.isUpdated = true;
        }
    };

    fetchNextPage = async (): Promise<void> => {
        /**
         * Pre-Fetch next page if there is one.
         */
        if (this.pagination.currentPage < this.pagination.totalPages && !this.isLoading) {
            const nextPage = this.pagination.currentPage + 1;
            const nextPageIdList = this.paginationHistory.get(nextPage);

            // If the next page is not already in the history, fetch it.
            if (!nextPageIdList) {
                const nextResponse = await searchAPI.searchPropertyAccounts({
                    data: this.search,
                    pageNumber: nextPage,
                    pageSize: this.pagination.itemsPerPage,
                    bankruptcyCaseId: this.caseDetailsStore.bankruptcyCaseId
                });

                // Double check that the pagination object matches the response
                if (this.pagination.itemsPerPage !== nextResponse.pagination.itemsPerPage ||
                    this.pagination.totalItems !== nextResponse.pagination.totalItems ||
                    this.pagination.totalPages !== nextResponse.pagination.totalPages || this.isLoading) {
                    console.warn("Possible Pagination mismatch");
                    return;
                }

                const idListPerPage: string[] = [];
                nextResponse.data.forEach((record) => {
                    this.searchRegistry.set(record.id, record);
                    idListPerPage.push(record.id);
                });
                this.setPaginationHistory(nextPage, idListPerPage);
            }
        }
    };

    setSearch = (search: IBankruptcySearchPropertyAccountsFormData): void => {
        this.resetSearchResults();
        this.search = search;
        this.loadSearch();
    };

    resetSearchResults = (): void => {
        this.setIsLoading(true);
        this.search = {
            Jurisdiction: '',
            Name: '',
            AccountNumber: '',
            GeoNumber: '',
            IncludeZeroDue: true
        }
        this.resetSearch();
        this.resetPagination();
        this.setIsLoading(false);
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
            this.isUpdated = false; // Reset the updated flag when changing pages
            this.loadSearch();
        }
    };

    setPagination = (pagination: IPagination) => {
        this.pagination = pagination;
    };

    setPaginationHistory = (page: number, idList: string[]) => {
        this.paginationHistory.set(page, idList);
    };

    setIsLoading = (loading: boolean): void => {
        this.isLoading = loading;
    };

    private resetSearch = (): void => {
        this.isUpdated = false;
        this.searchRegistry.clear();
    };

    private resetPagination = () => {
        this.paginationHistory.clear();
        this.setPagination({
            currentPage: 1,
            totalPages: 1,
            itemsPerPage: paginationStorage.get().pageSize,
            totalItems: 0
        });
    };
}
