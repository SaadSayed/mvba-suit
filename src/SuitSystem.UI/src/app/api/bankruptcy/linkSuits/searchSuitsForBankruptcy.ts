import { postAPI } from "../../configuration/axiosMethodCalls";
import { LinkSuitsAPI } from "./constants";
import { Request } from "../../../../TypeScript/BankruptcyCaseReactController.SearchSuitsForBankruptcyCase.request";
import { ReactResponseListModel } from "../../../../TypeScript/BankruptcyCaseReactController.SearchSuitsForBankruptcyCase.response";
import { PropertyAccountInSuitsForBankruptcyReactModel } from "../../../../TypeScript/PropertyAccountInSuitsForBankruptcyReactModel";
import { ILinkedSuit } from "../../../../pages/Bankruptcy/LinkedSuits/interfaces";
import { APItoLinkSuit } from "./transforms";

export const searchSuitsForBankruptcy = async (
    bankruptcyCaseId: string,
    debtorSearchTerms: string,
): Promise<ILinkedSuit[]> => {
    try {
        const request: Request= {
            Id: bankruptcyCaseId,
            DebtorSearchTerms: debtorSearchTerms,
        };
        const response = await postAPI(
            LinkSuitsAPI.Search,
            request,
        );
        const dataResponse: ReactResponseListModel<PropertyAccountInSuitsForBankruptcyReactModel> = response.data
        return dataResponse.Items.map(APItoLinkSuit);
    } catch (error: any) {
        return error?.response;
    }
}