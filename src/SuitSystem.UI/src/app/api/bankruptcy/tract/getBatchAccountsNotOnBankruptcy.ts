import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyTractsReactController.GetBatchAccountsNotOnBankruptcy.response';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyTractAPI } from './constants';
import { IListOptionWithId } from '../../../interfaces/IListOption';
import { KeyAndDescriptionReactModel } from '../../../../TypeScript/KeyAndDescriptionReactModel';
import { APIKeyAndDescriptionToListOptionWithId } from '../../../utilities/listOption/APIKeyAndDescriptionToListOption';

export interface IBatchAccountOnBankruptcy {
    bankruptcyCaseId: string;
    list: IListOptionWithId[];
}

export const getBatchAccountsNotOnBankruptcy = async (
    bankruptcyId: string,
): Promise<IBatchAccountOnBankruptcy> => {
    try {
        const response = await getAPI(`${BankruptcyTractAPI.GetBatchAccountsNotOnBankruptcy}${bankruptcyId}`);
        const dataResponse: ReactResponseListModel<KeyAndDescriptionReactModel> =
            response.data;
        return {
            bankruptcyCaseId: bankruptcyId,
            list: dataResponse.Items.map(APIKeyAndDescriptionToListOptionWithId)
        };
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
