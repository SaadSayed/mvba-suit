import { IBankruptcyParticipant, IBankruptcyParticipantFormData } from '../../../../pages/Bankruptcy/Participant/interfaces';
import { BankruptcyParticipantReactModel } from '../../../../TypeScript/BankruptcyParticipantReactModel';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyTrusteesReactController.Create.response';
import { Request } from '../../../../TypeScript/BankruptcyTrusteesReactController.Create.request';
import { loadPostAPICall } from '../../configuration/axiosMethodCalls';
import { BankruptcyParticipantAPI } from './constants';
import { APIToParticipant, formDataToAPICreateTrustee } from './transform';

export const createTrustee = async (
    data: IBankruptcyParticipantFormData,
    bankruptcyCaseId: string
): Promise<IBankruptcyParticipant> => {
    const request: Request = formDataToAPICreateTrustee(data, bankruptcyCaseId);
    try {
        const response = await loadPostAPICall(
            BankruptcyParticipantAPI.CreateTrustee,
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
