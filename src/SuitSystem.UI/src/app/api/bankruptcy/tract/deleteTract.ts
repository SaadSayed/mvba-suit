import { Alert } from '../../../../TypeScript/BankruptcyTractsReactController.Delete.response';
import { Request } from '../../../../TypeScript/BankruptcyTractsReactController.Delete.request';
import { deleteAPI, postAPI } from '../../configuration/axiosMethodCalls';
import { DeleteAPI } from '../../../stores/abstractStores/interfaces';
import { alertToast } from '../../configuration/alertToast';
import { AlertType } from '../../../interfaces/AlertType';
import { BankruptcyTractAPI } from './constants';
import { deleteAPICheck } from '../../configuration/deleteAPICheck';

export const deleteTract = async (
       data: DeleteAPI
): Promise<Alert> => {
     deleteAPICheck(data);
     const request: Request = {
         Ids: data.ids,
         AdminApprovedDeleteKnowingThereAreClaims: false
     };
    try {
        const response = await postAPI(BankruptcyTractAPI.Delete, request);
        const dataResponse: Alert =
            response.data;
        return  dataResponse;
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
