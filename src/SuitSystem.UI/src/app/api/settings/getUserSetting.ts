import { getAPI } from "../configuration/axiosMethodCalls";
import { UserSettingsAPI } from "./constants";
import { IUserPreference } from "../../stores/userSettings/interfaces";
import { ReactResponseModel } from "../../../TypeScript/UserPreferencesReactController.Get.response"
import { UserPreferenceReactModel } from "../../../TypeScript/UserPreferenceReactModel";
import { APIToUserPreference } from "./transforms/APIToUserPreference";

export const getUserSetting = async (
    id: string,
): Promise<IUserPreference | undefined> => {
    try {
        const response = await getAPI(`${UserSettingsAPI.Get}${id}`);
        const dataResponse: ReactResponseModel<UserPreferenceReactModel> =
            response.data;
        if (!dataResponse.Item) {
            return undefined;
        }
        return  APIToUserPreference(dataResponse.Item);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
