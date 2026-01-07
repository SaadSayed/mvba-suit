import { IListOption } from "../../../interfaces/IListOption";
import { getAPI } from "../../configuration/axiosMethodCalls";
import { checkResponseListModel } from "../../utils";
import { CoPlaintiffTypesAPI } from "./constants";

function convertToListItem(thing: {
    Name: string,
    Id: string
}): IListOption {
    return {
        value: thing.Id,
        label: thing.Name
    }
}

export const getCoPlaintiffTypesList = async (): Promise<IListOption[]> => {
    try {
        const response = await getAPI(CoPlaintiffTypesAPI.List);
        checkResponseListModel(response.data);
        return response.data.Items.map(convertToListItem);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
