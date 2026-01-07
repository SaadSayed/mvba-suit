import { deleteAPI } from "../configuration/axiosMethodCalls";
import { UserSettingsAPI } from "./constants";
import { Alert } from "../../../TypeScript/UserPreferencesReactController.Delete.response";

export const deleteUserSetting = async (
    settings: {
        id: string;
    },
): Promise<Alert> => {
    try {
        const response = await deleteAPI(`${UserSettingsAPI.Delete}${settings.id}`);
        const dataResponse: Alert = response.data;
        return dataResponse;
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
