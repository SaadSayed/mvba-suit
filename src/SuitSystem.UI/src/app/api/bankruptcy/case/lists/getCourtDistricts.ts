import { ListModel } from "../../../../../TypeScript/ListsController.GetBankruptcyCourtDistrictsForState.response";
import { IListOption } from "../../../../interfaces/IListOption";
import { getAPI } from "../../../configuration/axiosMethodCalls";

export const getCourtDistricts = async (stateId: string): Promise<IListOption[]> => {
    try {
        const response = await getAPI(`/Lists/GetBankruptcyCourtDistrictsForState/${stateId}`);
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
