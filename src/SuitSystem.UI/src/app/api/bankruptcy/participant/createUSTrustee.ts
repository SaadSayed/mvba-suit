import { IBankruptcyParticipant, IBankruptcyParticipantFormData } from '../../../../pages/Bankruptcy/Participant/interfaces';
import { BankruptcyParticipantReactModel } from '../../../../TypeScript/BankruptcyParticipantReactModel';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyUSTrusteesReactController.Create.response';
import { Request } from '../../../../TypeScript/BankruptcyUSTrusteesReactController.Create.request';
import { loadPostAPICall } from '../../configuration/axiosMethodCalls';
import { BankruptcyParticipantAPI } from './constants';
import { APIToParticipant, formDataToAPICreateUSTrustee } from './transform';

export const createUSTrustee = async (
    data: IBankruptcyParticipantFormData,
    bankruptcyCaseId: string
): Promise<IBankruptcyParticipant> => {
    const request: Request = formDataToAPICreateUSTrustee(data, bankruptcyCaseId);
    try {
        const response = await loadPostAPICall(
            BankruptcyParticipantAPI.CreateUSTrustee,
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
