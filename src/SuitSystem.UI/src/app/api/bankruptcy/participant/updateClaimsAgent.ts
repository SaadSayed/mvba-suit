import { IBankruptcyParticipant, IBankruptcyParticipantFormData } from '../../../../pages/Bankruptcy/Participant/interfaces';
import { BankruptcyParticipantReactModel } from '../../../../TypeScript/BankruptcyParticipantReactModel';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyClaimsAgentsReactController.Update.response';
import { Request } from '../../../../TypeScript/BankruptcyClaimsAgentsReactController.Update.request';
import { putAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyParticipantAPI } from './constants';
import { APIToParticipant, formDataToAPIUpdateClaimsAgent } from './transform';

export const updateClaimsAgent = async (
    data: IBankruptcyParticipantFormData,
    id: string
): Promise<IBankruptcyParticipant> => {
    const request: Request = formDataToAPIUpdateClaimsAgent(data, id);
    try {
        const response = await putAPI(
            BankruptcyParticipantAPI.UpdateClaimsAgent,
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
