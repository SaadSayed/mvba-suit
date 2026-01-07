import makeAutoObservable from 'mobx-store-inheritance';
import { addAbstractStore } from '../../abstractStores/AbstractStore';
import fileAPI from '../../../api/bankruptcy/files';
import { subscribeToBroadcastChannel } from '../../abstractStores/channels';
import { DeleteAPI } from '../../abstractStores/interfaces';
import { IListOption } from '../../../interfaces/IListOption';
import {
    IBankruptcyFile,
    IBankruptcyFileFormData,
    IBankruptcyFileUploadFormData
} from '../../../../pages/Bankruptcy/File/interfaces';
import { AlertType } from '../../../interfaces/AlertType';
import { alertToast } from '../../../api/configuration/alertToast';
import { Alert } from '../../../../TypeScript/Alert';
import { onBecomeObserved } from 'mobx';
import Debug from 'debug';
const log = Debug('BankruptcyFileStore');

class DefineStore {
    storeName = 'BankruptcyFileStore';
    itemName = 'file';
    broadcastChannel = new BroadcastChannel('bankruptcyFile');
    routeOnDelete = '/bankruptcy/';
    registry = new Map<string, IBankruptcyFile>();
    loadListAPI = fileAPI.list;
    getItemAPI = fileAPI.get;
    createItemAPI = fileAPI.upload;
    updateItemAPI = fileAPI.update;
    deleteItemAPI = fileAPI.delete;
}

export default class BankruptcyFileStore extends addAbstractStore(DefineStore) {
    fileTypes: IListOption[] = [];
    isDownloading = false;
    constructor(editPermissions: boolean) {
        super();
        this.setEditPermission(editPermissions);
        this.requireListId = true;
        makeAutoObservable(this);
        this.setRequireListId(true);
        subscribeToBroadcastChannel<IBankruptcyFileFormData>(this);
        onBecomeObserved(this, 'fileTypeList', this.loadFileTypes);
    }

    get fileList(): IBankruptcyFile[] {
        if (!this.list) return [];
        return [...this.list].sort((a: IBankruptcyFile, b: IBankruptcyFile) => {
            const dateA = new Date(a.lastUpdatedAt ?? 0).getTime();
            const dateB = new Date(b.lastUpdatedAt ?? 0).getTime();
            return dateB - dateA;
        });
    }

    get fileTypeList(): IListOption[] {
        return this.fileTypes;
    }

    loadFiles = async (id: string): Promise<void> => {
        await this.loadList(id);
    };

    getFile = async (
        id: string,
    ): Promise<IBankruptcyFile | undefined> => {
        return await this.getItem(id);
    };

    uploadFile = async (
        data: IBankruptcyFileUploadFormData
    ): Promise<IBankruptcyFile | undefined> => {
        return await this.createItem(data);
    };

    loadFileTypes = async (): Promise<void> => {
        try {
            this.setLoading(true);
            const types = await fileAPI.getFileTypes();
            if (types && types.length > 0) {
                this.fileTypes = types;
            }
        } catch (error) {
            alertToast({
                Type: AlertType.Danger,
                Text: `Failed to load file types`
            } as Alert);
        } finally {
            this.setLoading(false);
        }
    };

    updateFile = async (
        data: IBankruptcyFileFormData,
        fileId: string
    ): Promise<IBankruptcyFile | undefined> => {
        // File update uses a different method signature than other updateItem calls
        // File updates require both a file id and a bankruptcy case id
        if (!this.listId) {
            console.error('List ID is not set. Cannot update file.');
            return;
        }
        try {
            this.setLoading(true);
            const updatedItem = await fileAPI.update({data, id: fileId, bankruptcyId: this.listId});
            this.setItemToRegistry(updatedItem);
            this.broadcastMessage({ message: 'update', id: fileId, data });
            return updatedItem;
        } catch (error) {
            console.error('Failed to update file:', error);
        } finally {
            this.setLoading(false);
        }
    };

    downloadFile = async (fileId: string): Promise<void> => {
        log('Downloading file with ID:', fileId);
        if (!this.listId) {
            alertToast({
                Type: AlertType.Warning,
                Text: 'List ID is not set. Cannot download file.'
            } as Alert);
            return;
        }
        try {
            this.isDownloading = true;
            await fileAPI.download({
                apiKey: fileId,
                bankruptcyId: this.listId
            });
        } catch (error) {
            alertToast({
                Type: AlertType.Danger,
                Text: `Failed to download ${this.itemName}`
            } as Alert);
        } finally {
            this.isDownloading = false;
        }
    };

    deleteFile = async (data: DeleteAPI) => {
        if (!this.listId) {
            alertToast({
                Type: AlertType.Warning,
                Text: 'List ID is not set. Cannot delete file.'
            } as Alert);
            return;
        }
        const ids = [] 
        for (const id of data.ids) {
            const file: IBankruptcyFile | undefined = this.registry.get(id);
            if (file) {
                ids.push(file.id);
                this.registry.delete(id);
            } else {
                alertToast({
                    Type: AlertType.Warning,
                    Text: `File with ID ${id} not found in registry`
                } as Alert);
                return;
            }
        }
        try {
            await fileAPI.delete({
                ids: ids,
                bankruptcyId: this.listId
            });
        } catch (error) {
            console.error('Failed to delete file:', error);
        }
    };
}
