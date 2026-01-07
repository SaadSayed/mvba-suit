import { IBankruptcyParticipant, IBankruptcyParticipantFormData } from '../../../../pages/Bankruptcy/Participant/interfaces';
import { BankruptcyParticipantReactModel } from '../../../../TypeScript/BankruptcyParticipantReactModel';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyCustomParticipantsReactController.Update.response';
import { Request } from '../../../../TypeScript/BankruptcyCustomParticipantsReactController.Update.request';
import { putAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyParticipantAPI } from './constants';
import { APIToParticipant, formDataToAPICustomUpdate, formDataToAPIUpdate } from './transform';

export const updateCustom = async (
    data: IBankruptcyParticipantFormData,
    id: string
): Promise<IBankruptcyParticipant> => {
    const request: Request = formDataToAPICustomUpdate(data, id);
    try {
        const response = await putAPI(
            BankruptcyParticipantAPI.UpdateCustom,
            request
        );
        const dataResponse: ReactResponseModel<BankruptcyParticipantReactModel> =
            response.data;
        return APIToParticipant(
            dataResponse.Item as BankruptcyParticipantReactModel
        );
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
