import { ReactResponseModel } from '../../../../TypeScript/BankruptcyDebtorOtherBusinessNamesReactController.Get.response';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { DebtorOtherBusinessNamesReactModel } from '../../../../TypeScript/DebtorOtherBusinessNamesReactModel';
import { DebtorOtherBuisinessNameAPI } from './constants';
import { APIToOtherBusinessNames } from './transforms';
import { IDebtorOtherBusinessNames } from '../../../../pages/Bankruptcy/DebtorOtherBusinessNames/interfaces';

export const getNames = async (
    bankruptcyCaseId: string,
): Promise<IDebtorOtherBusinessNames> => {
    try {
        const response = await getAPI(`${DebtorOtherBuisinessNameAPI.Get}${bankruptcyCaseId}`);
        const dataResponse: ReactResponseModel<DebtorOtherBusinessNamesReactModel> =
            response.data;
        return  APIToOtherBusinessNames(dataResponse.Item as DebtorOtherBusinessNamesReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
