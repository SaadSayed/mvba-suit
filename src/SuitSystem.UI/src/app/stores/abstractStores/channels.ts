import { IBroadcastChannel } from "../../interfaces/IBroadcastChannel";

export function subscribeToBroadcastChannel<T>(store: any) {
   store.broadcastChannel.onmessage = (e: {
    data: IBroadcastChannel<T & { id: string; }>;
   }) => {
        switch(e.data.message) {
            case "update":
                store.loadList();
                store.getItem(e.data.id);
                break;
            case "delete":
                store.loadList();
                break;
            case "create":
                store.loadList();
                break;
        }
    }
}