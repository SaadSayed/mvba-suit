import { IBankruptcyTract } from '../../../../pages/Bankruptcy/Tract/interfaces';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyTractsReactController.List.response';
import { BankruptcyTractReactModel } from '../../../../TypeScript/BankruptcyTractReactModel';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyTractAPI } from './constants';
import { APIToTract } from './transforms';

export const getTractList = async (
    bankruptcyCaseId: string,
): Promise<IBankruptcyTract[]> => {
    try {
        const response = await getAPI(`${BankruptcyTractAPI.List}${bankruptcyCaseId}`);
        const dataResponse: ReactResponseListModel<BankruptcyTractReactModel> =
            response.data;
        return  dataResponse.Items.map(APIToTract);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
