import { Request } from '../../../../TypeScript/AccountsReactController.SearchAccountsToAddBankruptcyTract.request';
import { ReactPageableResponseListModel } from '../../../../TypeScript/AccountsReactController.SearchAccountsToAddBankruptcyTract.response';
import { loadPostAPICall } from '../../configuration/axiosMethodCalls';
import { PaginatedResult, PagingParams } from '../../../stores/pagination';
import { IBankruptcySearchPropertyAccounts } from './interfaces';
import { PropertyAccountSearchResultReactModel } from '../../../../TypeScript/PropertyAccountSearchResultReactModel';
import { BankruptcySearchPropertyAccountsAPI } from './constants';
import { APIToSearch } from './transforms';
import { IBankruptcySearchPropertyAccountsFormData } from '../../../../pages/Bankruptcy/SearchPropertyAccounts/interfaces';

export const searchPropertyAccounts = async ({
    data,
    pageNumber,
    pageSize,
    bankruptcyCaseId
}:  {
    data: IBankruptcySearchPropertyAccountsFormData, // For the case where no search is performed
    pageNumber: number ,
    pageSize: number,
    bankruptcyCaseId: string
}): Promise<PaginatedResult<IBankruptcySearchPropertyAccounts[]>> => {

    const request: Request = {
        BankruptcyCaseId: bankruptcyCaseId,
        PageNumber: pageNumber,
        PageSize: pageSize,
        JurisdictionKey: data.Jurisdiction,
        SearchName: data.Name,
        SearchAccountNumber: data.AccountNumber,
        SearchGeoNumber: data.GeoNumber,
        IncludeZeroDue: data.IncludeZeroDue,
    };

    try {
        const response = await loadPostAPICall(
            BankruptcySearchPropertyAccountsAPI.Search,
            request
        );
        const dataResponse:  ReactPageableResponseListModel<PropertyAccountSearchResultReactModel> =
            response.data;
        const items = dataResponse.Items as PropertyAccountSearchResultReactModel[];
        const list = items.map(APIToSearch);
        const pagination = new PagingParams(
            dataResponse?.Pagination ?? undefined
       );
        return new PaginatedResult<IBankruptcySearchPropertyAccounts[]>(list, pagination);
        
    } catch (error: any) {
        return error?.response;
    }
};
