import { UserPreferenceReactModel } from "../../../../TypeScript/UserPreferenceReactModel";
import { IUserPreference, UserPreferenceType } from "../../../stores/userSettings/interfaces";

export function APIToUserPreference(api: UserPreferenceReactModel): IUserPreference {

    const setting = {
        id: api.DomainId,
        apiId: api.Id, // 
        settingIds: api.SettingIds,
        userLoginName: api.UserKey,
        type: api.Type as UserPreferenceType,
        version: api.Version,
    };
    console.log("Transformed IUserPreference:", setting);
    return setting;
}