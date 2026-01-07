import { postAPI } from "../../configuration/axiosMethodCalls";
import { LinkSuitsAPI } from "./constants";
import { Request } from "../../../../TypeScript/BankruptcyCaseReactController.RemoveMultipleSuitsFromBankruptcyCase.request";
import { Alert } from "../../../../TypeScript/BankruptcyCaseReactController.RemoveMultipleSuitsFromBankruptcyCase.response";

export const removeSuitFromBankruptcy = async (
    bankruptcyCaseId: string,
    suitIds: string[],
): Promise<Alert> => {
    try {
        const request: Request= {
            BankruptcyCaseId: bankruptcyCaseId,
            CaseIds: suitIds,
        };
        const response = await postAPI(
            LinkSuitsAPI.Remove,
            request,
        );
        const dataResponse: Alert = response.data
        return dataResponse
    } catch (error: any) {
        return error?.response;
    }
}