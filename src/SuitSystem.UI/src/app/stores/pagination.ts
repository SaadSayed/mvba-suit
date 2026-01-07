import { Pagination } from '../../TypeScript/Pagination';
import { storage } from './storage/storage';

export interface IPagination {
    currentPage: number;
    totalPages: number;
    itemsPerPage: number;
    totalItems: number;
}

export enum PageType {
    Page = 'page',
    Infinite = 'scroll'
}

export function paginate<T>(array: T[], pagination: IPagination): T[] {
    const { currentPage, itemsPerPage } = pagination;
    return array.slice(
        (currentPage - 1) * itemsPerPage,
        currentPage * itemsPerPage
    );
}

/**
   * Use this class to create a paginated result.
 */
export class PaginatedResult<T> {
    data: T;
    pagination: IPagination;

    constructor(data: T, pagination: IPagination) {
        this.data = data;
        this.pagination = pagination;
    }
}

const size = storage.get('pageSize') || '100';

export class PagingParams {
    currentPage;
    totalPages;
    itemsPerPage;
    totalItems;

    constructor(pagination?: Pagination) {
        this.currentPage = pagination?.CurrentPage ?? 1;
        this.itemsPerPage = pagination?.ItemsPerPage ?? parseFloat(size);
        this.totalPages = pagination?.TotalPages ?? 1;
        this.totalItems = pagination?.TotalItems ?? 0;
    }
}
