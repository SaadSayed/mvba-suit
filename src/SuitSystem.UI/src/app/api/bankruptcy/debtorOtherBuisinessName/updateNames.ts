import { ReactResponseModel } from '../../../../TypeScript/BankruptcyDebtorOtherBusinessNamesReactController.Update.response';
import { Request } from '../../../../TypeScript/BankruptcyDebtorOtherBusinessNamesReactController.Update.request';
import { getAPI, putAPI } from '../../configuration/axiosMethodCalls';
import { DebtorOtherBusinessNamesReactModel } from '../../../../TypeScript/DebtorOtherBusinessNamesReactModel';
import { DebtorOtherBuisinessNameAPI } from './constants';
import { APIToOtherBusinessNames } from './transforms';
import { IDebtorOtherBusinessNames, IDebtorOtherBusinessNamesFormData } from '../../../../pages/Bankruptcy/DebtorOtherBusinessNames/interfaces';

export const updateNames = async (
    data: IDebtorOtherBusinessNamesFormData,
    bankruptcyCaseId: string,
): Promise<IDebtorOtherBusinessNames> => {
    try {
        const request: Request = {
            BankruptcyCaseId: bankruptcyCaseId,
            DBAs: data.DBAs.split('\n'),
            FDBAs: data.FDBAs.split('\n'),
        };
        const response = await putAPI(DebtorOtherBuisinessNameAPI.Update, request);
        const dataResponse: ReactResponseModel<DebtorOtherBusinessNamesReactModel> =
            response.data;
        return  APIToOtherBusinessNames(dataResponse.Item as DebtorOtherBusinessNamesReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
