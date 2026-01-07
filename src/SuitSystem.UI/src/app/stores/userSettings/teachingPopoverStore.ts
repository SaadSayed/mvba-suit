import { set } from 'date-fns';
import { IUserPreference, UserPreferenceType } from './interfaces';
import { UserSettingsStore } from './store';
import settings from '../../api/settings';
import { json } from 'stream/consumers';

// Currently we will only use one global teaching popover setting per user
export const TEACHER_POPOVER_DOMAIN_ID = 'global-teaching-popover';

export class TeachingStore {
    dissmissedPopovers: Set<string> = new Set<string>();
    userSettingsStore: UserSettingsStore;

    constructor(userSettingsStore: UserSettingsStore) {
        this.userSettingsStore = userSettingsStore;
    }

    get teachingPoperoverList(): IUserPreference[] {
        // There should be only one teaching popover setting per user
        // but we return an array in case we want to support multiple in the future
        return Array.from(
            this.userSettingsStore.settingsStore.registry.values()
        ).filter(
            (setting) => setting.type === UserPreferenceType.TeachingPopover
        );
    }

    setDissmissedPopoversList() {
        this.dissmissedPopovers = this.teachingPoperoverList.reduce(
            (set, setting) => {
                if (!setting.settingIds || setting.settingIds.length === 0) {
                    return set;
                }
                setting.settingIds.forEach((popoverId: string) =>
                    set.add(popoverId)
                );
                return set;
            },
            new Set<string>()
        );
    }

    registerSetting = (settingId: string) => {
        // check for existing teaching popover setting
        const exists =
            this.userSettingsStore.settingsStore.registry.has(settingId);
        console.log(
            'Registering teaching popover setting with id:',
            settingId,
            'Exists:',
            exists
        );
        if (!exists) {
            const newSetting = {
                id: settingId,
                type: UserPreferenceType.TeachingPopover,
                settingIds: []
            };

            console.log(
                'Creating new teaching popover setting with id:',
                settingId
            );
            this.userSettingsStore.settingsStore.createSetting(newSetting);
        }
        this.setDissmissedPopoversList();
        console.log('Current dismissed popovers:', Array.from(this.dissmissedPopovers));
    };

    dissmissPopover = async (settingId: string) => {
        this.setDissmissedPopoversList();
        this.dissmissedPopovers.add(settingId);
        const poperoverSetting = this.teachingPoperoverList[0];
        console.log('Dismissing popover with id:', settingId);
        console.log(
            'Current dismissed popovers:',
            Array.from(this.dissmissedPopovers)
        );
        console.log('Teaching popover setting to update:', poperoverSetting);
        if (poperoverSetting) {
            const updatedList = Array.from(this.dissmissedPopovers)
          
            this.userSettingsStore.settingsStore.updateSetting({
                ...poperoverSetting,
                settingIds: updatedList
            });
        }
    };

    shouldDisplayPopover = (settingId: string): boolean => {
        console.log('Should display popover check for id:', settingId);
        this.setDissmissedPopoversList();
        console.log(
            'Current dismissed popovers:',
            Array.from(this.dissmissedPopovers)
        );
        return !this.dissmissedPopovers.has(settingId);
    };

    resetDismissedPopovers = async () => {
        this.dissmissedPopovers.clear();
        const poperoverSetting = this.teachingPoperoverList[0];
        if (poperoverSetting) {
            this.userSettingsStore.settingsStore.updateSetting({
                ...poperoverSetting,
                settingIds: []
            });
        }
    };
}
