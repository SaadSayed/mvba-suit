import { getAPI } from '../../configuration/axiosMethodCalls';
import { CommonBankruptcyAttorneyAPI } from './constants';
import { ReactResponseListModel } from '../../../../TypeScript/CommonBankruptcyAttorneysController.List.response';
import { CommonBankruptcyAttorneyListItemModel } from '../../../../TypeScript/CommonBankruptcyAttorneyListItemModel';
import { APIToBankruptcyAttorney } from './transforms/APIToBankruptcyAttorney';
import { ICommonBankruptcyAttorney } from '../../../../pages/reference/CommonBankruptcyAttorneys/interface';

export const getAttorneyList = async (): Promise<ICommonBankruptcyAttorney[]> => {
    try {
        const response = await getAPI(CommonBankruptcyAttorneyAPI.List);
        const dataResponse: ReactResponseListModel<CommonBankruptcyAttorneyListItemModel> =
            response.data;
        return  dataResponse.Items.map(APIToBankruptcyAttorney);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
