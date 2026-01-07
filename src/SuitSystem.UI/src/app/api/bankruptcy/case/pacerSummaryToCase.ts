
import { postAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyCaseAPI } from './constants';
import { Request} from "../../../../TypeScript/BankruptcyCaseReactController.PopulateBankruptcyCaseModel.request";

import {ReactResponseModel } from "../../../../TypeScript/BankruptcyCaseReactController.PopulateBankruptcyCaseModel.response";
import { BankruptcyCaseReactModel } from '../../../../TypeScript/BankruptcyCaseReactModel';
import { IBankruptcyCase } from '../../../../pages/Bankruptcy/CaseDetails/interfaces';
import { APIToCase } from './transforms/transforms';

export const pacerSummaryToCase = async (
    pacerSummary: string,
): Promise<IBankruptcyCase> => {
    const request: Request = {
        PacerSummary: pacerSummary,
    };
    try {
        const response = await postAPI(BankruptcyCaseAPI.PacerSummaryToCase, request);
        const responseData: ReactResponseModel<BankruptcyCaseReactModel> = response.data;
        if (!responseData || !responseData.Item) {
            throw new Error('No data returned from API');
        }
        return APIToCase(responseData.Item);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
