import { IMVBAAttorney } from "../../stores/attorneyMVBA/interfaces";
import { getAPI } from "../configuration/axiosMethodCalls";
import { ReactResponseModel } from "../../../TypeScript/AttorneysReactController.Get.response"
import { AttorneyReactModel } from "../../../TypeScript/AttorneyReactModel";
import { APIToMVBAAttorney } from "./transforms";

export const getMVBAAttorney = async (id: string): Promise<IMVBAAttorney> => {
    try {
        const response = await getAPI(`AttorneysReact/Get/${id}`);
        const dataResponse: ReactResponseModel<AttorneyReactModel> =
            response.data;
        return APIToMVBAAttorney(dataResponse.Item as AttorneyReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
