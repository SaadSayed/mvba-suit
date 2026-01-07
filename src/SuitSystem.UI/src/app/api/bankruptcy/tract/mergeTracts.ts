import { Alert } from '../../../../TypeScript/Alert';
import { Request } from '../../../../TypeScript/BankruptcyTractsReactController.Merge.request';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyTractsReactController.Merge.response';
import { TractPropertyAccountListItemReactModel } from '../../../../TypeScript/TractPropertyAccountListItemReactModel';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyTractAPI } from './constants';

export const mergeTracts = async ({
    bankruptcyId,
    propertyAccountIds,
    propertyDescription
}: {
    bankruptcyId: string;
    propertyAccountIds: string[];
    propertyDescription: string;
}): Promise<Alert> => {
    const request: Request = {
        Id: bankruptcyId,
        ItemIds: propertyAccountIds,
        PropertyDescription: propertyDescription
    };
    try {
        const response = await postAPI(
            BankruptcyTractAPI.Merge,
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
