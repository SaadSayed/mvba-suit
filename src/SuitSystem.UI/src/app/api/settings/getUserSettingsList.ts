import { getAPI } from "../configuration/axiosMethodCalls";
import { UserSettingsAPI } from "./constants";
import { IUserPreference } from "../../stores/userSettings/interfaces";
import { ReactResponseListModel } from "../../../TypeScript/UserPreferencesReactController.List.response"
import { UserPreferenceReactModel } from "../../../TypeScript/UserPreferenceReactModel";
import { APIToUserPreference } from "./transforms/APIToUserPreference";

export const getUserSettingsList = async (
    loginName: string,
): Promise<IUserPreference[]> => {
    try {
        const response = await getAPI(`${UserSettingsAPI.List}${loginName}`);
        const dataResponse: ReactResponseListModel<UserPreferenceReactModel> =
            response.data;
        return  dataResponse.Items.map(APIToUserPreference);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
