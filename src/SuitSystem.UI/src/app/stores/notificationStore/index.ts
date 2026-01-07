import makeAutoObservable from 'mobx-store-inheritance';
import { IBroadcastChannel } from '../../interfaces/IBroadcastChannel';
import { asyncNotificationStorage } from '../storage/AsynNotifications/notificationStorage';
import { IAsyncNotification } from '../storage/AsynNotifications/interface';
import { storage } from '../storage/storage';
import { subscribeToNotificationBroadcastChannel } from './broadcastChannel';

export const NOTIFICATION_STORE_NAME = 'NotificationStore';

export default class NotificationStore {
    loading: boolean = false;
    notificationRegistry = new Map<string, IAsyncNotification>();
    lastUpdated = new Date().toISOString();
    storeName = NOTIFICATION_STORE_NAME;
    count: number = 0;
    broadcastChannel = new BroadcastChannel(this.storeName);

    constructor() {
        makeAutoObservable(this);
        this.loadList();
        subscribeToNotificationBroadcastChannel<IAsyncNotification>(this);
    }

    get notificationList() {
        return Array.from(this.notificationRegistry.values()).sort((a, b) => {
            return new Date(b.date).getTime() - new Date(a.date).getTime();
        });
    }

    getCount = () => {
        let count = 0;
        for (const notification of this.notificationList) {
            if (!notification.isRead) {
                count++;
            }
        }
        this.setCount(count);
        return count;
    }

    broadcastMessage = (msg: IBroadcastChannel<IAsyncNotification>) => {
        this.broadcastChannel.postMessage({
            message: msg.message,
        });
    };

    loadList = () => {
        this.loading = true;
        this.notificationRegistry.clear();
        const notifications = asyncNotificationStorage.get();
        notifications.forEach((notification) => {
            this.setNotification(notification);
        });
        this.getCount();
        this.loading = false;
    };

    removeNotifications = (ids: string[]) => {
        ids.forEach((id) => {
            this.deleteNotification(id);
        });
        this.setLastUpdated();
        this.broadcastMessage({ message: 'delete' });
        this.getCount();
    };

    toggleIsRead = (ids: string[]) => {
        ids.forEach((id) => {
            this.toggleIsReadNotification(id);
        });
        this.setLastUpdated();
        this.loadList();
        this.broadcastMessage({ message: 'update' });
        this.getCount();
    };

    setLastUpdated = () => {
        const date = new Date().toISOString();
        this.lastUpdated = date;
        storage.set(this.storeName, date);
    };

    private setNotification = (notification: IAsyncNotification) => {
        this.notificationRegistry.set(notification.id, notification);
        this.setLastUpdated();
    };

    private setCount = (count: number) => {
        this.count = count;
    }

    private toggleIsReadNotification = (id: string) => {
        const notification = this.notificationRegistry.get(id);
        if (notification) {
            notification.isRead = !notification.isRead;
            this.notificationRegistry.set(id, notification);
            asyncNotificationStorage.toggleIsRead(id);
        }
        
    };

    private deleteNotification = (id: string) => {
        this.notificationRegistry.delete(id);
        asyncNotificationStorage.remove(id);
    };
}
