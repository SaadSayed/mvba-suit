
export const USER_PREFERENCE_VERSION = '1.0.0';
export enum UserPreferenceType {
    // These are global settings that apply across all domains
    Theme = 'Theme',
    FontSize = 'FontSize',
    FormAlignment = 'FormAlignment',
    Multiselect = 'Multiselect',
    MaximumListSize = 'MaximumListSize',
    TeachingPopover = 'TeachingPopover',

    // These are domain-specific settings
    TableColumnSettings = 'TableColumnSettings', // IE: Choose which columns are visible in tables and their order
    ListView = 'ListView', // <-- Global list view preference. May also be overridden by domain-specific setting
}

export interface IUpdateUserSetting {
    settingIds: string[];  
    type: UserPreferenceType;
}

export interface ICreateUserSetting extends IUpdateUserSetting {
    id: string; // location context. IE: 'bankruptcy-tracts-list-view' or 'global-theme'
}

export interface IUserPreference extends ICreateUserSetting {
    apiId: string; // <-- the unique ID from the API Used for updates/deletes
    userLoginName: string;
    version: string; // USER_PREFERENCE_VERSION;
}

