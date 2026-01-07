import { postAPI } from "../../configuration/axiosMethodCalls";
import { LinkSuitsAPI } from "./constants";
import { Request } from "../../../../TypeScript/BankruptcyCaseReactController.AddSuitsToBankruptcyCase.request";
import { Alert } from "../../../../TypeScript/BankruptcyCaseReactController.AddSuitsToBankruptcyCase.response";

export const addSuitsToBankruptcy = async (
    bankruptcyCaseId: string,
    suitIds: string[],
): Promise<Alert> => {
    try {
        const request: Request= {
            BankruptcyCaseId: bankruptcyCaseId,
            CaseIds: suitIds,
      
        };
        const response = await postAPI(
            LinkSuitsAPI.Link,
            request,
        );
        const dataResponse: Alert = response.data
        return dataResponse
    } catch (error: any) {
        return error?.response;
    }
}