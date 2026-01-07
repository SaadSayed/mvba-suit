import NotificationStore from '.';
import { IBroadcastChannel } from '../../interfaces/IBroadcastChannel';

export function subscribeToNotificationBroadcastChannel<T>(store: NotificationStore) {
    store.broadcastChannel.onmessage = (e: {
        data: IBroadcastChannel<T & { id: string }>;
    }) => {
        switch (e.data.message) {
            case 'update':
                store.loadList();

                break;
            case 'delete':
                store.loadList();

                break;
            case 'create':
                store.loadList();
                break;
        }
    };
}
