import { IBankruptcyCourt } from '../../../../pages/reference/BankruptcyCourt/interfaces';
import { BankruptcyCourtListItemModel } from '../../../../TypeScript/BankruptcyCourtListItemModel';
import { BankruptcyCourtModel } from '../../../../TypeScript/BankruptcyCourtModel';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyCourtsController.List.response';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyCourtsAPI } from './constants';
import { APIListToBankruptcyCourt } from './transforms/APIToBankruptcyCourt';

export const getCourtList = async (): Promise<IBankruptcyCourt[]> => {
    try {
        const response = await getAPI(BankruptcyCourtsAPI.List);
        const dataResponse: ReactResponseListModel<BankruptcyCourtListItemModel> =
            response.data;
        return dataResponse.Items.map(APIListToBankruptcyCourt);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
