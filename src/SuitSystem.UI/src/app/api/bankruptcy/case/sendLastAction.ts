
import { postAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyCaseAPI } from './constants';

export const sendLastAction = async (
    id: string,
): Promise<void> => {
    try {
        await postAPI(`${BankruptcyCaseAPI.SendLastAction}${id}`, {});
      
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
