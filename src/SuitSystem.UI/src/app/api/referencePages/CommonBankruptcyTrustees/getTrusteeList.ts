import { getAPI } from '../../configuration/axiosMethodCalls';
import { ReactResponseListModel } from '../../../../TypeScript/CommonBankruptcyAttorneysController.List.response';
import { ICommonBankruptcyTrustee } from '../../../../pages/reference/CommonBankruptcyTrustees/interfaces';
import { APIToBankruptcyTrustee } from './transform/APIToBankruptcyTrustee';
import { CommonBankruptcyTrusteesAPI } from './constants';
import { CommonBankruptcyAttorneyListItemModel } from '../../../../TypeScript/CommonBankruptcyAttorneyListItemModel';

export const getTrusteeList = async (): Promise<ICommonBankruptcyTrustee[]> => {
    try {
        const response = await getAPI(CommonBankruptcyTrusteesAPI.List);
        const dataResponse: ReactResponseListModel<CommonBankruptcyAttorneyListItemModel> =
            response.data;
        return dataResponse.Items.map(APIToBankruptcyTrustee);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
