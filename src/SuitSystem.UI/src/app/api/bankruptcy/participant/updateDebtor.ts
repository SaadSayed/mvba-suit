import { IBankruptcyDebtorFormData, IBankruptcyParticipant } from '../../../../pages/Bankruptcy/Participant/interfaces';
import { BankruptcyParticipantReactModel } from '../../../../TypeScript/BankruptcyParticipantReactModel';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyDebtorsReactController.Update.response';
import { Request } from '../../../../TypeScript/BankruptcyDebtorsReactController.Update.request';
import { putAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyParticipantAPI } from './constants';
import { APIToParticipant, formDataToAPIUpdateDebtor } from './transform';

export const updateDebtor = async (
    data: IBankruptcyDebtorFormData,
    id: string
): Promise<IBankruptcyParticipant> => {
    const request: Request = formDataToAPIUpdateDebtor(data, id);
    try {
        const response = await putAPI(
            BankruptcyParticipantAPI.UpdateDebtor,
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
