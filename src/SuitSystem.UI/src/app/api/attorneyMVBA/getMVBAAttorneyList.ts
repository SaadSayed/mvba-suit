import { IMVBAAttorney } from "../../stores/attorneyMVBA/interfaces";
import { getAPI } from "../configuration/axiosMethodCalls";
import { ReactResponseListModel } from "../../../TypeScript/AttorneysReactController.List.response"
import { AttorneyReactModel } from "../../../TypeScript/AttorneyReactModel";
import { APIToMVBAAttorney } from "./transforms";

export const getMVBAAttorneyList = async (): Promise<IMVBAAttorney[]> => {
    try {
        const response = await getAPI('AttorneysReact/List');
        const dataResponse: ReactResponseListModel<AttorneyReactModel> =
            response.data;
        return dataResponse.Items.map(APIToMVBAAttorney);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
