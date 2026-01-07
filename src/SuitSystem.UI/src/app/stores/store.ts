import { createContext, useContext } from 'react';

import SystemStore from './systemStore';
import UserStore from './userStore';
import CommonStore from './commonStore';

import LayoutStore from './layoutStore';
import NotificationStore from './notificationStore';
import CommentStore from './commentStore';
import DialogStore from './layoutStore/dialogStore';

interface Store {
    // User and System Stores
    userStore: UserStore;
    systemStore: SystemStore;
    layoutStore: LayoutStore;
    notificationStore: NotificationStore;

    // Reference Stores
    commonStore: CommonStore;
    commentStore: CommentStore; // Optional, if you have a comment store
}
export class RootStore implements Store {
    commonStore: CommonStore;
    notificationStore: NotificationStore;
    userStore: UserStore;
    systemStore: SystemStore;
    layoutStore: LayoutStore;
    commentStore: CommentStore; // Optional, if you have a comment store

    constructor() {
        this.commonStore = new CommonStore();
        this.notificationStore = new NotificationStore();
        this.userStore = new UserStore();
        this.systemStore = new SystemStore();
        this.layoutStore = new LayoutStore();
        this.commentStore = new CommentStore();
    }
}
export const rootStore = new RootStore();

export const StoreContext = createContext(rootStore);

export function useStore() {
    return useContext(StoreContext);
}
