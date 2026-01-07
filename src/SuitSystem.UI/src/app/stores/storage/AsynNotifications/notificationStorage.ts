import { storage } from "../storage";
import { IAsyncNotification } from "./interface";

export const asyncNotificationStorage = {
    get: () => {
        const notifications = storage.get('asyncNotifications') as unknown as
            | IAsyncNotification[]
            | undefined;
        if (!notifications) return [];
        return notifications;
    },
    set: (notification: IAsyncNotification) => {
        const currentList = asyncNotificationStorage.get();
        currentList.push(notification);
        storage.set('asyncNotifications', currentList);
    },
    setAll: (notifications: IAsyncNotification[]) => {
        const currentList = asyncNotificationStorage.get();
        notifications.forEach((notification) => {
            currentList.push(notification);
        });
        storage.set('asyncNotifications', currentList);
    },
    remove: (id: string) => {
        const currentList = asyncNotificationStorage.get();
        const index = currentList.findIndex((item) => item.id === id);
        if (index !== -1) {
            currentList.splice(index, 1);
            storage.set('asyncNotifications', currentList);
        }
    },
    removeAll: () => {
        storage.remove('asyncNotifications');
    },
    toggleIsRead: (id: string) => {
        const currentList = asyncNotificationStorage.get();
        const index = currentList.findIndex((item) => item.id === id);
        if (index !== -1) {
            currentList[index].isRead = !currentList[index].isRead;
            storage.set('asyncNotifications', currentList);
        }
    }
}