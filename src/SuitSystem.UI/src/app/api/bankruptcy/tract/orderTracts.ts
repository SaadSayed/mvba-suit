import { IBankruptcyTract } from '../../../../pages/Bankruptcy/Tract/interfaces';
import { BankruptcyTractReactModel } from '../../../../TypeScript/BankruptcyTractReactModel';
import { Request } from '../../../../TypeScript/BankruptcyTractsReactController.Order.request';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyTractsReactController.Order.response';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyTractAPI } from './constants';
import { APIToTract } from './transforms';

export const orderTracts = async (
    sort: {
    SortOrder: 'accountnumber' | 'assessedname' | 'totaldue';
    OrderDirection: 'ascending' | 'descending';
    Id: string; // bankruptcy case id
}): Promise<IBankruptcyTract[]> => {
    const request: Request = {
        Id: sort.Id, // bankruptcy case id
        SortOrder: sort.SortOrder, // accountnumber | assessedname | totaldue
        OrderDirection: sort.OrderDirection //  ascending | descending
    };
    try {
        const response = await postAPI(BankruptcyTractAPI.Order, request);
        const responseData: ReactResponseListModel<BankruptcyTractReactModel> =
            response.data;
        return response.data.Items.map(APIToTract);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
