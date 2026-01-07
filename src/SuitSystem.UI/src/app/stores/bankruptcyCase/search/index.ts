import makeAutoObservable from 'mobx-store-inheritance';
import { IBankruptcySearch } from '../../../api/bankruptcy/search/interface';
import { IPagination } from '../../pagination';
import { paginationStorage } from '../../storage/storage';
import { IBankruptcyAdvancedSearchFormData } from '../../../../pages/Bankruptcy/AdvancedSearch/interfaces';
import { IListOption } from '../../../interfaces/IListOption';
import { getJurisdictions } from '../../../api/common/getJurisdictions';
import { getChapterTypes } from '../../../api/bankruptcy/case/lists/chapterTypes';
import { getCourtDistricts } from '../../../api/bankruptcy/case/lists/getCourtDistricts';
import { getStatusTypes } from '../../../api/bankruptcy/case/lists/getStatusTypes';
import { generateDocumentSetup } from '../../../api/bankruptcy/case/generateDocumentSetup';
import { onBecomeObserved } from 'mobx';
import { ASSET_INDICATOR_LIST } from '../../../../pages/Bankruptcy/CaseDetails/Edit/form/ASSET_INDICATOR_LIST';
import { ADVANCED_SEARCH_DEFAULT, SORT_BY_LIST } from './constant';
import searchAPI from '../../../api/bankruptcy/search';

export default class BankruptcySearchStore {
    searchRegistry = new Map<string, IBankruptcySearch>();
    isLoading = false;
    isDownloadCSV = false;
    isUpdated = false; // Indicates if the search results have been updated
    pagination: IPagination = {
        currentPage: 1,
        totalPages: 1,
        itemsPerPage: paginationStorage.get().pageSize,
        totalItems: 0
    };
    paginationHistory = new Map<number, string[]>();
    searchTerm = '';
    advancedSearch: IBankruptcyAdvancedSearchFormData = ADVANCED_SEARCH_DEFAULT;
    // Advanced Search Form Lists
    claimantList: IListOption[] = [];
    chapterTypeList: IListOption[] = [];
    courtList: IListOption[] = [];
    statusList: IListOption[] = [];
    activityTypeList: IListOption[] = [];
    assetTypeList: IListOption[] = ASSET_INDICATOR_LIST;
    sortByList: IListOption[] = SORT_BY_LIST;

    constructor() {
        makeAutoObservable(this);
        onBecomeObserved(this, 'claimantList', this.loadClaimantTypes);
        onBecomeObserved(this, 'chapterTypeList', this.loadChapterTypes);
        onBecomeObserved(this, 'courtList', this.loadCourts);
        onBecomeObserved(this, 'statusList', this.loadBankruptcyStatusTypes);
        onBecomeObserved(this, 'activityTypeList', this.loadActivityTypes);
    }

    get searchList(): IBankruptcySearch[] {
        const idList = this.paginationHistory.get(this.pagination.currentPage);
        if (idList) {
            return idList.map((id) =>
                this.searchRegistry.get(id)
            ) as IBankruptcySearch[];
        } else {
            this.loadSearch();
            return [];
        }
    }

    isReadyToSearch = (): boolean => {
        return this.searchTerm.trim() !== '' || this.isAdvancedSearch()
    }

    isAdvancedSearch = (): boolean => {
        return JSON.stringify(this.advancedSearch) !== JSON.stringify(ADVANCED_SEARCH_DEFAULT);
    }

    loadSearch = async (): Promise<void> => {
        if (this.isLoading || this.isUpdated || !this.isReadyToSearch()) {
            return;
        }

        this.setIsLoading(true);
        try {
            const response =
                this.isAdvancedSearch()
                    ? await searchAPI.advancedSearch({
                          data: this.advancedSearch,
                          pageSize: this.pagination.itemsPerPage,
                          pageNumber: this.pagination.currentPage
                      })
                    : await searchAPI.search(
                          this.searchTerm,
                          this.pagination.currentPage,
                          this.pagination.itemsPerPage
                      );
            if (!response || response.data.length === 0) {
                // Handle no results found
                this.resetSearchCriteria();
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
        if (this.pagination.currentPage < this.pagination.totalPages) {
            const nextPage = this.pagination.currentPage + 1;
            const nextPageIdList = this.paginationHistory.get(nextPage);
            // If the next page is not already in the history, fetch it.
            if (!nextPageIdList) {
                const nextResponse =
                    this.isAdvancedSearch()
                        ? await searchAPI.advancedSearch({
                              data: this.advancedSearch,
                              pageNumber: nextPage,
                              pageSize: this.pagination.itemsPerPage
                          })
                        : await searchAPI.search(
                              this.searchTerm,
                              nextPage,
                              this.pagination.itemsPerPage
                          );
                const idListPerPage: string[] = [];
                nextResponse.data.forEach((record) => {
                    this.searchRegistry.set(record.id, record);
                    idListPerPage.push(record.id);
                });
                this.setPaginationHistory(nextPage, idListPerPage);
            }
        }
    };

    setSearchTerm = async (term: string): Promise<void> => {
        if (!term || term.trim() === '') {
            this.resetSearchCriteria();
        } else {
            // It's a new search. We need to reset everything.
            this.resetSearchCriteria();
            this.searchTerm = term;
            await this.loadSearch();
        }
    };

    setAdvancedSearch = async (
        data: IBankruptcyAdvancedSearchFormData
    ): Promise<void> => {
        this.resetSearchCriteria();
        this.advancedSearch = data;
        await this.loadSearch();
    };

    resetSearchCriteria = (): void => {
        this.isUpdated = false; // Reset the updated flag when resetting search criteria
        this.searchRegistry.clear();
        this.resetPagination();
        // Advanced search vs. basic search is determined by whether advancedSearch is default or not.
        this.advancedSearch = ADVANCED_SEARCH_DEFAULT;
        this.searchTerm = '';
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
        if (history && history.length > 0) {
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

    /**
     * Load the advanced search form lists.
     */
    loadClaimantTypes = async (): Promise<void> => {
        const response = await getJurisdictions();
        if (response) {
            this.claimantList = response;
        }
    };

    loadChapterTypes = async (): Promise<void> => {
        const response = await getChapterTypes();
        if (response) {
            this.chapterTypeList = response;
        }
    };

    loadCourts = async (): Promise<void> => {
        const response = await getCourtDistricts('tx');
        if (response) {
            this.courtList = response;
        }
    };

    loadBankruptcyStatusTypes = async (): Promise<void> => {
        const response = await getStatusTypes();
        if (response) {
            this.statusList = response;
        }
    };

    loadActivityTypes = async (): Promise<void> => {
        const response = await generateDocumentSetup();
        if (response) {
            this.activityTypeList = response.documentTypes.map((doc) => ({
                value: doc.id,
                label: doc.name
            }));
        }
    };

    setIsLoading = (loading: boolean): void => {
        this.isLoading = loading;
    };

    /**
     * CSV Download functionality can be implemented here.
     */
    downloadCSV = async (ids: string[]): Promise<void> => {
        try {
            this.isDownloadCSV = true;
            await searchAPI.downloadCSV(ids);
        } catch (error) {
            console.error('Error downloading CSV:', error);
        } finally {
            this.isDownloadCSV = false;
        }
    };
}
