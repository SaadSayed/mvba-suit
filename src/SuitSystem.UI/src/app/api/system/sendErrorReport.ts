import Debug from 'debug';
import { postAPI } from '../configuration/axiosMethodCalls';
import { setLastErrorUrl } from '../configuration/utils';

const log = Debug(`api:sendErrorReport`);

export const sendErrorReport = async (data: {
    Url: string,
    Data: string,
    ErrorMessage: string
}): Promise<void> => {
    log('data: ', data);
    setLastErrorUrl(data.Url);
    try {
       // const response = await postAPI(`/ErrorReporting/Report`, data);
      //  return response.data;

    // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
