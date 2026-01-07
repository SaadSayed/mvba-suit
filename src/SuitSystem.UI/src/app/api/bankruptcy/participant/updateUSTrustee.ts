import { IBankruptcyParticipant, IBankruptcyParticipantFormData } from '../../../../pages/Bankruptcy/Participant/interfaces';
import { BankruptcyParticipantReactModel } from '../../../../TypeScript/BankruptcyParticipantReactModel';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyUSTrusteesReactController.Update.response';
import { Request } from '../../../../TypeScript/BankruptcyUSTrusteesReactController.Update.request';
import { putAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyParticipantAPI } from './constants';
import { APIToParticipant, formDataToAPIUpdateUSTrustee } from './transform';

export const updateUSTrustee = async (
    data: IBankruptcyParticipantFormData,
    id: string
): Promise<IBankruptcyParticipant> => {
    const request: Request = formDataToAPIUpdateUSTrustee(data, id);
    try {
        const response = await putAPI(
            BankruptcyParticipantAPI.UpdateUSTrustee,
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
