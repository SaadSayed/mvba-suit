import { IBankruptcyParticipant } from '../../../../pages/Bankruptcy/Participant/interfaces';
import { BankruptcyParticipantReactModel } from '../../../../TypeScript/BankruptcyParticipantReactModel';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyParticipantsReactController.List.response';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyParticipantAPI } from './constants';
import { APIToParticipant } from './transform';

export const getParticipantList = async (
    bankruptcyCaseId: string,
): Promise<IBankruptcyParticipant[]> => {
    try {
        const response = await getAPI(`${BankruptcyParticipantAPI.List}${bankruptcyCaseId}`);
        const dataResponse: ReactResponseListModel<BankruptcyParticipantReactModel> =
            response.data;
        return  dataResponse.Items.map(APIToParticipant)
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
