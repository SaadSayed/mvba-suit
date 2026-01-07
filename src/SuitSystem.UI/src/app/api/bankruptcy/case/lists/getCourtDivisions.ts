import { Request } from "../../../../../TypeScript/ListsController.GetBankruptcyCourtDivisionsForStateAndDistrict.request";
import { ListModel } from "../../../../../TypeScript/ListsController.GetBankruptcyCourtDivisionsForStateAndDistrict.response";
import { IListOption } from "../../../../interfaces/IListOption";
import { getAPI, loadPostAPICall } from "../../../configuration/axiosMethodCalls";

export const getCourtDivisions = async (stateId: string, districtId: string): Promise<IListOption[]> => {
    const request: Request = {
        StateKey: stateId,
        CourtDistrictKey: districtId
    }
    try {
        const response = await loadPostAPICall('/Lists/GetBankruptcyCourtDivisionsForStateAndDistrict', request);
        const dataResponse: ListModel =
            response.data;
        return dataResponse.Values.map(item => ({
            value: item.Identifier,
            label: item.DisplayText
        }));
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
