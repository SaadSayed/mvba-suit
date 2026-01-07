import { Alert } from '../../../../TypeScript/CommonBankruptcyAttorneysController.Delete.response';
import { Request } from '../../../../TypeScript/BankruptcyCourtsController.Delete.request';
import { loadPostAPICall } from '../../configuration/axiosMethodCalls';
import { BankruptcyCourtsAPI } from './constants';
import { DeleteAPI } from '../../../stores/abstractStores/interfaces';

export const deleteCourts = async (props: DeleteAPI): Promise<Alert> => {
    const request: Request = {
        ItemIds: props.ids as string[],
    };
    try {
        const response = await loadPostAPICall(
            BankruptcyCourtsAPI.Delete,
            request
        );
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
