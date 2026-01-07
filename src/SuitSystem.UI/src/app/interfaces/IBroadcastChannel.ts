export type BroadcastChannelMessageType = 'update' | 'delete' | 'create' | 'reload' | 'gridView';

export interface IBroadcastChannel<T> {
    message: BroadcastChannelMessageType;
    data?: T;
    id?: string;
    routeOnDelete?: string;
}
