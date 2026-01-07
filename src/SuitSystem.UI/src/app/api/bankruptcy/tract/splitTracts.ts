import { Alert } from '../../../../TypeScript/Alert';
import { Request } from '../../../../TypeScript/BankruptcyTractsReactController.Split.request';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyTractsReactController.Split.response';
import { TractPropertyAccountListItemReactModel } from '../../../../TypeScript/TractPropertyAccountListItemReactModel';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyTractAPI } from './constants';

export const splitTracts = async ({
    tractId, 
    propertyAccountIds,
}: {
    tractId: string;
    propertyAccountIds: string[];
}): Promise<Alert> => {
    const request: Request = {
        Id: tractId,
        ItemIds: propertyAccountIds,
    };
    try {
        const response = await postAPI(
            BankruptcyTractAPI.Split,
            request
        );
        // TractPropertyAccountListItemReactModel is a unique type. 
        const responseData:  ReactResponseListModel<TractPropertyAccountListItemReactModel>  = response.data;
        return responseData.Alert;
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
