import { Request  } from '../../../../TypeScript/BankruptcyPacerNameCorrectionsController.Delete.request';
import { Alert  } from '../../../../TypeScript/BankruptcyPacerNameCorrectionsController.Delete.response';
import { DeleteAPI } from '../../../stores/abstractStores/interfaces';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { PacerAPI } from './constants';

export const deletePacer = async (
    props: DeleteAPI
): Promise<Alert> => {
    try {
        const request: Request = {
            ItemIds: props.ids as string[],
        }
        const response = await postAPI(PacerAPI.Delete, request);
        const dataResponse =
            response.data as Alert
        return dataResponse;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
