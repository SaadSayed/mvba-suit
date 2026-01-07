import { ReactPageableResponseListModel } from '../../../../TypeScript/BankruptcySearchReactController.AdvancedSearch.response';
import { loadPostAPICall } from '../../configuration/axiosMethodCalls';
import { BankruptcySearchAPI } from './constants';
import { BankruptcyCaseListingReactModel } from '../../../../TypeScript/BankruptcyCaseListingReactModel';
import { APIToSearch, formDataToAPIRequest } from './transforms';
import { IBankruptcySearch } from './interface';
import { PaginatedResult, PagingParams } from '../../../stores/pagination';
import { IBankruptcyAdvancedSearchFormData } from '../../../../pages/Bankruptcy/AdvancedSearch/interfaces';

export const advancedSearch = async ({
    data,
    pageNumber,
    pageSize
}: {
    data: IBankruptcyAdvancedSearchFormData;
    pageNumber: number;
    pageSize: number;
}): Promise<PaginatedResult<IBankruptcySearch[]>> => {
    const request = formDataToAPIRequest({ data, pageSize, pageNumber });
    try {
        const response = await loadPostAPICall(
            BankruptcySearchAPI.AdvancedSearch,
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
