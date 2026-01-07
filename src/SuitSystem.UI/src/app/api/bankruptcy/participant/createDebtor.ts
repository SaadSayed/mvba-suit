import { IBankruptcyDebtorFormData, IBankruptcyParticipant } from '../../../../pages/Bankruptcy/Participant/interfaces';
import { BankruptcyParticipantReactModel } from '../../../../TypeScript/BankruptcyParticipantReactModel';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyDebtorsReactController.Create.response';
import { Request } from '../../../../TypeScript/BankruptcyDebtorsReactController.Create.request';
import { loadPostAPICall } from '../../configuration/axiosMethodCalls';
import { BankruptcyParticipantAPI } from './constants';
import { APIToParticipant, formDataToAPICreateDebtor } from './transform';

export const createDebtor = async (
    data: IBankruptcyDebtorFormData,
    bankruptcyCaseId: string
): Promise<IBankruptcyParticipant> => {
    const request: Request = formDataToAPICreateDebtor(data, bankruptcyCaseId);
    try {
        const response = await loadPostAPICall(
            BankruptcyParticipantAPI.CreateDebtor,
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
