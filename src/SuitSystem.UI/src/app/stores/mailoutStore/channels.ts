import { IBroadcastChannel } from '../../interfaces/IBroadcastChannel';
import JurisdictionDefaultStore from './jurisdictionDefaultStore';
import JurisdictionLetterStore from './jurisdictionLetterStore';
import LetterTemplateStore from './letterTemplateStore';
import WorkOrderStore from './workOrderStore';

export function subscribeToWorkOrderBroadcastChannel<T>(store: WorkOrderStore) {
    store.broadcastChannel.onmessage = (e: {
        data: IBroadcastChannel<T & { id: string }>;
    }) => {
        switch (e.data.message) {
            case 'update':
                store.loadWorkOrderList();
                if (e?.data?.id) {
                    store.getWorkOrderById(e.data.id);
                }
                break;
            case 'delete':
                store.loadWorkOrderList();
                break;
            case 'create':
                store.loadWorkOrderList();
                break;
        }
    };
}

export function subscribeToJurisdictionLetterBroadcastChannel<T>(
    store: JurisdictionLetterStore
) {
    store.broadcastChannel.onmessage = (e: {
        data: IBroadcastChannel<T & { id: string }>;
    }) => {
        switch (e.data.message) {
            case 'update':
                store.loadFullLetterList();
                break;
            case 'delete':
                store.loadFullLetterList();
                break;
            case 'create':
                store.loadFullLetterList();
                break;
        }
    };
}

export function subscribeToJurisdictionDefaultBoadcastChannel<T>(
    store: JurisdictionDefaultStore
) {
    store.broadcastChannel.onmessage = (e: {
        data: IBroadcastChannel<T & { id: string }>;
    }) => {
        switch (e.data.message) {
            case 'update':
                store.loadJurisdictionDefaultList();
                break;
        }
    };
}

export function subscribeToLetterTemplateBoadcastChannel<T>(
    store: LetterTemplateStore
) {
    store.broadcastChannel.onmessage = (e: {
        data: IBroadcastChannel<T & { id: string }>;
    }) => {
        switch (e.data.message) {
            case 'update':
                store.resetAndLoad();
                break;
            case 'reload':
                store.resetAndLoad();
                break;
            case 'create':
                store.resetAndLoad();
                break;
            case 'delete':
                store.resetAndLoad();
                break;
        }
    };
}
