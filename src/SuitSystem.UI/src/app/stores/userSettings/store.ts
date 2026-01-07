import SettingsStore from "./settingsStore";
import { RootStore, rootStore } from '../store';
import { createContext, useContext } from 'react';
import { TeachingStore } from "./teachingPopoverStore";

interface Store {
    settingsStore: SettingsStore;
    teachingStore: TeachingStore
}

export class UserSettingsStore implements Store {
    settingsStore: SettingsStore;
    teachingStore: TeachingStore 

    constructor(rootStore: RootStore) {
        this.settingsStore = new SettingsStore(rootStore);
        this.teachingStore = new TeachingStore(this);
    }
}

export const userSettingsStore = new UserSettingsStore(rootStore);
export const StoreContext = createContext(userSettingsStore);

export function useUserSettingsStore() {
    return useContext(StoreContext);
}