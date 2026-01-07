import { IBankruptcyParticipant } from '../../../../pages/Bankruptcy/Participant/interfaces';
import { BankruptcyParticipantReactModel } from '../../../../TypeScript/BankruptcyParticipantReactModel';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyParticipantsReactController.Get.response';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyParticipantAPI } from './constants';
import { APIToParticipant } from './transform';

export const getParticipant = async (
    id: string,
): Promise<IBankruptcyParticipant> => {
    try {
        const response = await getAPI(`${BankruptcyParticipantAPI.Get}${id}`);
        const dataResponse: ReactResponseModel<BankruptcyParticipantReactModel> =
            response.data;
        return  APIToParticipant(dataResponse.Item as BankruptcyParticipantReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
