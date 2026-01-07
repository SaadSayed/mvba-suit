import { toJS } from 'mobx';
import { AbstractConstructor } from './AbstractConstructor';
import { IBroadcastChannel } from '../../interfaces/IBroadcastChannel';
import Debug from 'debug';
import { Alert } from '../../../TypeScript/Alert';
import { AlertType } from '../../interfaces/AlertType';
import { alertToast } from '../../api/configuration/alertToast';
import { DeleteAPI, DeleteAPIOptions } from './interfaces';
import { a } from 'vitest/dist/chunks/suite.d.FvehnV49';
import { isString } from '../../utilities/types/isString';
import { TEACHER_POPOVER_DOMAIN_ID } from '../userSettings/teachingPopoverStore';
const log = Debug('app:stores:');

export interface IAbstractData {
    canEdit: boolean;
    isView: boolean;
    isDisabled: boolean;
}

export interface IGetItemOptions {
    isCorrectType?: (item: any) => boolean;
}

export function addAbstractStore<T extends AbstractConstructor<object>>(
    Ctor: T
) {
    abstract class AbstractStore extends Ctor {
        lastUpdated: string | null = null;
        listUpdated = false;
        loading = false;
        data: IAbstractData = {
            canEdit: false,
            isView: true,
            isDisabled: false
        };
        requireListId: boolean | undefined = undefined;
        listId: string | undefined = undefined;
        abstract storeName: string;
        abstract itemName: string;
        abstract broadcastChannel: BroadcastChannel;
        abstract registry: Map<string, any>;
        abstract routeOnDelete: string;

        // abstract API methods
        abstract loadListAPI(listId?: string): Promise<any[]>;
        abstract getItemAPI(id: string, listId?: string): Promise<any>;
        abstract createItemAPI(data: any, listId?: string): Promise<any>;
        abstract updateItemAPI(data: any, id: string): Promise<any>;
        abstract deleteItemAPI(
            data: DeleteAPI,
            options?: DeleteAPIOptions
        ): Promise<Alert>;

        setRequireListId = (require: boolean) => {
            this.requireListId = require;
        };

        setListId = (id: string) => {
            if (this.listId === id) return;
            this.listId = id;
            this.setListUpdated(false);
        };

        resetListId = () => {
            this.listId = undefined;
        };

        setEditPermission = (canEdit: boolean) => {
            this.data.canEdit = canEdit;
        };

        isView = () => {
            return this.data.isView;
        };

        setView = (isView: boolean) => {
            if (this.data.canEdit) {
                this.data.isView = isView;
            }
        };

        toggleView = () => {
            if (this.data.canEdit) {
                this.data.isView = !this.data.isView;
            }
        };

        setLastUpdated = () => {
            const date = new Date().toISOString();
            this.lastUpdated = date;
        };

        broadcastMessage = (msg: IBroadcastChannel<any>) => {
            log(`${this.storeName}: broadcasting message`, msg);
            this.broadcastChannel.postMessage({
                message: msg.message,
                data: msg.data,
                id: msg.id,
                routeOnDelete: msg.routeOnDelete
            });
        };

        broadcastUnsubscribe = () => {
            this.broadcastChannel.close();
        };

        setLoading = (loading: boolean) => {
            this.loading = loading;
        };

        setListUpdated = (listUpdated: boolean) => {
            this.listUpdated = listUpdated;
        };

        getItemFromRegistry = (id: string) => {
            return this.registry.get(id);
        };

        setItemToRegistry = (item: any) => {
            if (!item || !item.id) {
                console.error(
                    `${this.storeName}: setItemToRegistry called with invalid item`,
                    item
                );
                return;
            }
            if (item.id === TEACHER_POPOVER_DOMAIN_ID) {
                console.log(
                    `${this.storeName}: Adding item with TEACHER_POPOVER_DOMAIN_ID to registry`,
                    item
                );
            }
            this.registry.set(item.id, item);
            this.setLastUpdated();
        };

        /**
         * Common Store CRUD Operations
         */
        get list() {
            if (this.listUpdated) {
                return Array.from(this.registry.values());
            } else {
                this.requireListId
                    ? this.loadList(this.listId)
                    : this.loadList();
                return [];
            }
        }

        loadList = async (id?: string, forceLoad?: boolean) => {
         
            if (forceLoad) {
                log(`${this.storeName}: force loading list`);
                this.registry.clear();
                this.resetListId();
                this.listUpdated = false;
                this.setLoading(false);
                if (id) {
                    this.setListId(id);
                }
            }

            if (!id && this.requireListId && !forceLoad) {
                log(
                    `${this.storeName}: listId is required but not provided, skipping load`
                );
                this.registry.clear();
                return;
            }

            if (id && !forceLoad) {
                // Don't load the list if we have already loaded it
                if (this.listId === id && this.listUpdated) { 
                    log(`${this.storeName}: list already loaded for listId: ${this.listId}`);
                    return; }
                // Clear the registry if the listId is different
                if (this.listId && this.listId !== id) {
                    log(`${this.storeName}: clearing registry for new listId`);
                    this.listUpdated = false;
                    this.resetListId();
                    this.registry.clear();
                }

                /**
                 * VERY IMPORTANT
                 * If we are loading a new list, we need to set the listId to the new id
                 */
                this.setListId(id);
            }

            // Check to see if we need to load the list
            if (this.listUpdated || this.loading) {
                return;
            }

            try {
                this.setLoading(true);
                const list = id
                    ? await this.loadListAPI(id)
                    : await this.loadListAPI();
                if (list) {
                    if (id === 'mthornton') {
                      
                            list.forEach((item: any) => {
                                console.log('Item loaded for mthornton:', item.id);
                            });
                       
                    }
                    list.forEach((item: any) => {
                        this.setItemToRegistry(item);
                    });
                }
                if (list?.length === 0) {
                    console.warn(`${this.storeName}: Loaded empty list`);
                }
            } catch (error) {
                console.error(`${this.storeName}: Error loading list`, error);
            } finally {
                this.setLoading(false);
                this.setListUpdated(true);
            }
        };

        getItem = async (
            id: string,
            options?: IGetItemOptions
        ): Promise<any | undefined> => {
            if (!id) {
                log(`${this.itemName} called without id`, id);
                return undefined;
            }
            const a = this.getItemFromRegistry(id);
            const itemExists = a !== undefined;
            const isCorrectType =
                options?.isCorrectType && itemExists
                    ? options.isCorrectType(a)
                    : itemExists;
            if (isCorrectType) {
                return toJS(a);
            }
            try {
                this.setLoading(true);
                const item = this.requireListId ? this.getItemAPI(id, this.listId) :  this.getItemAPI(id);
                this.setItemToRegistry(item);
                return item;
            } catch (error) {
                alertToast({
                    Type: AlertType.Danger,
                    Text: `Failed to get ${this.itemName}`
                } as Alert);
                log(error);
            } finally {
                this.setLoading(false);
            }
        };

        createItem = async (data: any): Promise<any | undefined> => {
            if (!this.data.canEdit) {
                alertToast({
                    Type: AlertType.Warning,
                    Text: `You do not have permission to create ${this.itemName}`
                } as Alert);
                log(
                    `${this.storeName}: createItem called but canEdit is false`
                );
                return undefined;
            }
            try {
                this.setLoading(true);
                const newItem = this.requireListId
                    ? await this.createItemAPI(data, this.listId)
                    : await this.createItemAPI(data);
                log(`${this.storeName}: create ${this.itemName}`, newItem);
                this.setItemToRegistry(newItem);
                this.broadcastMessage({ message: 'create' });
                return newItem;
            } catch (error) {
                alertToast({
                    Type: AlertType.Danger,
                    Text: `Failed to create ${this.itemName}`
                } as Alert);
                log(error);
            } finally {
                this.setLoading(false);
            }
        };

        updateItem = async (
            data: any,
            id: string,
            apiId?: string // <-- the unique ID from the API Used for updates/deletes
        ): Promise<any | undefined> => {
            if (!this.data.canEdit) {
                alertToast({
                    Type: AlertType.Warning,
                    Text: `You do not have permission to edit ${this.itemName}`
                } as Alert);
                log(
                    `${this.storeName}: updateItem called but canEdit is false`
                );
                return undefined;
            }
            log('update item');
            try {
                this.setLoading(true);
                const updatedItem = await this.updateItemAPI(data, apiId ?? id);
                this.setItemToRegistry(updatedItem);
                this.broadcastMessage({ message: 'update', id, data });
                return updatedItem;
            } catch (error) {
                alertToast({
                    Type: AlertType.Danger,
                    Text: `Failed to update ${this.itemName}`
                } as Alert);
                log(error);
            } finally {
                this.setLoading(false);
            }
        };

        deleteItem = async (data: DeleteAPI, options?: DeleteAPIOptions) => {
            if (options) {
                log('deleteItem called with options: ', options);
            }
            if (!this.data.canEdit) {
                alertToast({
                    Type: AlertType.Warning,
                    Text: `You do not have permission to delete ${this.itemName}`
                } as Alert);
                log(
                    `${this.storeName}: deleteItem called but canEdit is false`
                );
                return;
            }
            try {
                this.setLoading(true);
                const alert = await this.deleteItemAPI(
                    {
                        ids: data.ids,
                        listId: options?.useListId ? this.listId : undefined
                    },
                    options
                );
                if (!alert || alert.Type !== AlertType.Success) {
                    throw new Error(`Failed to delete ${this.itemName}`);
                }
                data.ids.forEach((id) => {
                    this.registry.delete(id);
                    this.broadcastMessage({
                        message: 'delete',
                        id,
                        routeOnDelete: this.routeOnDelete
                    });
                });
                this.setLastUpdated();
            } catch (error) {
                alertToast({
                    Type: AlertType.Danger,
                    Text: `Failed to delete ${this.itemName}`
                } as Alert);
                log(error);
            } finally {
                this.setLoading(false);
            }
        };
    }
    return AbstractStore;
}
