import makeAutoObservable from 'mobx-store-inheritance';

import mailoutAPI from '../../api/mailout';
import Debug from 'debug';
import { IWorkOrderFile } from '../../interfaces/IFile';
import { IListOption } from '../../interfaces/IListOption';
import { addAbstractStore } from '../abstractStores/AbstractStore';
import { IFileEditFormData, IFileUploadFormData } from '../../../pages/Mailouts/WorkOrders/Files/Upload/interface';
import { subscribeToBroadcastChannel } from '../abstractStores/channels';
import { alertToast } from '../../api/configuration/alertToast';
import { Alert } from '../../../TypeScript/Alert';
import { AlertType } from '../../interfaces/AlertType';
import { DeleteAPI } from '../abstractStores/interfaces';

const log = Debug('WorkOrderFileStore');

class DefineStore {
    storeName = 'WorkOrderFileStore';
    itemName = 'file';
    broadcastChannel = new BroadcastChannel('workOrderFile');
    routeOnDelete = '/workOrder/';
    registry = new Map<string, IWorkOrderFile>();
    loadListAPI = mailoutAPI.getFiles;
    getItemAPI = mailoutAPI.getFile;
    createItemAPI = mailoutAPI.uploadFile;
    updateItemAPI = mailoutAPI.updateFile;
    deleteItemAPI = mailoutAPI.deleteFile;
}

export default class WorkOrderFileStore extends addAbstractStore(DefineStore) {
    fileTypes: IListOption[] = [];
    isDownloading = false;
    constructor(editPermissions: boolean) {
        super();
        this.setEditPermission(editPermissions);
        this.requireListId = true;
        makeAutoObservable(this);
        this.setRequireListId(true);
        subscribeToBroadcastChannel<IFileEditFormData>(this);
    }

    get fileList(): IWorkOrderFile[] {
        if (!this.list) return [];
        return [...this.list].sort((a: IWorkOrderFile, b: IWorkOrderFile) => {
            const hasUpdateA = !!a.updateDate;
            const hasUpdateB = !!b.updateDate;

            // both have updateDate -> sort by updateDate desc
            if (hasUpdateA && hasUpdateB) {
            const updatedA = new Date(a.updateDate ?? 0).getTime() || 0;
            const updatedB = new Date(b.updateDate ?? 0).getTime() || 0;
            return updatedB - updatedA;
            }

            // one has updateDate -> that one comes first
            if (hasUpdateA && !hasUpdateB) return -1;
            if (!hasUpdateA && hasUpdateB) return 1;

            // neither has updateDate -> sort by createdDate desc
            const createdA = new Date(a.createDate ?? 0).getTime() || 0;
            const createdB = new Date(b.createDate ?? 0).getTime() || 0;
            return createdB - createdA;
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
    ): Promise<IWorkOrderFile | undefined> => {
        return await this.getItem(id);
    };

    uploadFile = async (
        data: IFileUploadFormData
    ): Promise<IWorkOrderFile | undefined> => {
        log('Uploading file with data:', data);
        return await this.createItem(data);
    };

    updateFile = async (
        data: IFileEditFormData,
        fileId: string
    ): Promise<IWorkOrderFile | undefined> => {
        // File update uses a different method signature than other updateItem calls
        // File updates require both a file id and a bankruptcy case id
        if (!this.listId) {
            console.error('List ID is not set. Cannot update file.');
            return;
        }
        try {
            this.setLoading(true);
            const updatedItem = await mailoutAPI.updateFile({data, fileId, workOrderId: this.listId});
            this.setItemToRegistry(updatedItem);
            this.broadcastMessage({ message: 'update', id: fileId, data });
            log("Updated file:", updatedItem);
            return updatedItem;
        } catch (error) {
            console.error('Failed to update file:', error);
        } finally {
            this.setLoading(false);
        }
    };

    downloadFile = async (fileId: string): Promise<void> => {
        log('Downloading file with ID:', fileId);
        log('Downloading File Store List ID:', this.listId);
        if (!this.listId) {
            alertToast({
                Type: AlertType.Warning,
                Text: 'List ID is not set. Cannot download file.'
            } as Alert);
            return;
        }
        try {
            this.isDownloading = true;
            await mailoutAPI.downloadFile({
                fileId,
                workOrderId: this.listId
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
            const file: IWorkOrderFile | undefined = this.registry.get(id);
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
            await mailoutAPI.deleteFile({
                ids: ids,
                workOrderId: this.listId
            });
        } catch (error) {
            console.error('Failed to delete file:', error);
        }
    };
}