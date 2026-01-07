import { Request } from '../../../../TypeScript/BankruptcySearchReactController.Search.request';
import { ReactPageableResponseListModel } from '../../../../TypeScript/BankruptcySearchReactController.Search.response';
import { loadPostAPICall } from '../../configuration/axiosMethodCalls';
import { BankruptcySearchAPI } from './constants';
import { BankruptcyCaseListingReactModel } from '../../../../TypeScript/BankruptcyCaseListingReactModel';
import { APIToSearch } from './transforms';
import { IBankruptcySearch } from './interface';
import { PaginatedResult, PagingParams } from '../../../stores/pagination';

export const search = async (
    searchQuery: string,
    pageNumber: number ,
    pageSize: number 
): Promise<PaginatedResult<IBankruptcySearch[]>> => {

    const request: Request = {
        PageSize: pageSize,
        Query: searchQuery,
        PageNumber: pageNumber 
    };
    if (!searchQuery || searchQuery.trim() === '') {
        return new PaginatedResult<IBankruptcySearch[]>([], new PagingParams());
    }
    try {
        const response = await loadPostAPICall(
            BankruptcySearchAPI.Search,
            request
        );
        const dataResponse: ReactPageableResponseListModel<BankruptcyCaseListingReactModel> =
            response.data;
        const items = dataResponse.Items as BankruptcyCaseListingReactModel[];
        const list = items.map(APIToSearch);
        const pagination = new PagingParams(
            dataResponse?.Pagination ?? undefined
        );
        return new PaginatedResult<IBankruptcySearch[]>(list, pagination);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
