import { postAPI, putAPI } from "../configuration/axiosMethodCalls";
import { UserSettingsAPI } from "./constants";
import { ICreateUserSetting, IUserPreference, USER_PREFERENCE_VERSION } from "../../stores/userSettings/interfaces";
import { ReactResponseModel } from "../../../TypeScript/UserPreferencesReactController.Create.response";
import { Request } from "../../../TypeScript/UserPreferencesReactController.Create.request";
import { UserPreferenceReactModel } from "../../../TypeScript/UserPreferenceReactModel";
import { APIToUserPreference } from "./transforms/APIToUserPreference";

export const createUserSetting = async (
    settings: ICreateUserSetting,
): Promise<IUserPreference> => {
    const request: Request = {
        DomainId: settings.id,
        SettingIds: settings.settingIds,
        Type: settings.type,
        Version: USER_PREFERENCE_VERSION,
    }; 
    try {
        const response = await postAPI(UserSettingsAPI.Create, request);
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
