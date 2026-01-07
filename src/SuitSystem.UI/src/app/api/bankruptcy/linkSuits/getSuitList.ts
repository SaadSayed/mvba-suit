import { getAPI, postAPI } from '../../configuration/axiosMethodCalls';
import { LinkSuitsAPI } from './constants';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyCaseReactController.ListLinkedSuits.response';
import { Alert } from '../../../../TypeScript/BankruptcyCaseReactController.AddSuitsToBankruptcyCase.response';
import { IListOption, IListOptionWithId } from '../../../interfaces/IListOption';
import { KeyAndDescriptionReactModel } from '../../../../TypeScript/KeyAndDescriptionReactModel';
import { APIKeyAndDescriptionToListOption, APIKeyAndDescriptionToListOptionWithId } from '../../../utilities/listOption/APIKeyAndDescriptionToListOption';

export const getSuitList = async (
    bankruptcyCaseId: string
): Promise<IListOptionWithId[]> => {
    try {
        const response = await getAPI(
            `${LinkSuitsAPI.List}${bankruptcyCaseId}`
        );
        const dataResponse: ReactResponseListModel<KeyAndDescriptionReactModel> =
            response.data;
        return dataResponse.Items.map(APIKeyAndDescriptionToListOptionWithId);
    } catch (error: any) {
        return error?.response;
    }
};
