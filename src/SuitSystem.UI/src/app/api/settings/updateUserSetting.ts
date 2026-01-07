import { postAPI, putAPI } from "../configuration/axiosMethodCalls";
import { UserSettingsAPI } from "./constants";
import { IUserPreference, IUpdateUserSetting, USER_PREFERENCE_VERSION, UserPreferenceType } from "../../stores/userSettings/interfaces";
import { ReactResponseModel } from "../../../TypeScript/UserPreferencesReactController.Update.response";
import { Request } from "../../../TypeScript/UserPreferencesReactController.Update.request";
import { UserPreferenceReactModel } from "../../../TypeScript/UserPreferenceReactModel";
import { APIToUserPreference } from "./transforms/APIToUserPreference";

export const updateUserSetting = async (
    settings: IUpdateUserSetting,
    id: string
): Promise<IUserPreference> => {
    const request: Request = {
        Id: id,
        SettingIds: settings.settingIds,
        Type: settings.type,
        Version: USER_PREFERENCE_VERSION,
    }; 
    console.log('Update request payload:', request);
    try {
        const response = await putAPI(UserSettingsAPI.Update, request);
        const dataResponse: ReactResponseModel<UserPreferenceReactModel> =
            response.data;
        if (!dataResponse.Item) {
            throw new Error('No item returned from createUserSetting API');
        }
        return APIToUserPreference(dataResponse.Item);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
