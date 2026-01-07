import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyAttorneysReactController.List.response';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyAttorneyAPI } from './constants'
import { APIToAttorney } from './transform';
import { BankruptcyAttorneyReactModel } from '../../../../TypeScript/BankruptcyAttorneyReactModel';
import { IBankruptcyAttorney } from '../../../../pages/Bankruptcy/Attorney/interfaces';

export const getAttorneyList = async (
    bankruptcyCaseId: string,
): Promise<IBankruptcyAttorney[]> => {
    try {
        const response = await getAPI(`${BankruptcyAttorneyAPI.List}${bankruptcyCaseId}`);
        const dataResponse: ReactResponseListModel<BankruptcyAttorneyReactModel> =
            response.data;
        return  dataResponse.Items.map(APIToAttorney);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
