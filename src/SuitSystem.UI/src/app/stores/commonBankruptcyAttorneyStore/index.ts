import makeAutoObservable from 'mobx-store-inheritance';
import { ICommonBankruptcyAttorneyFormData } from '../../../pages/reference/CommonBankruptcyAttorneys/Edit/interfaces';
import { ICommonBankruptcyAttorney } from '../../../pages/reference/CommonBankruptcyAttorneys/interface';
import attorneyAPI from '../../api/referencePages/CommonBankruptcyAttorneys';
import { addAbstractStore } from '../abstractStores/AbstractStore';
import { addDownloadLabels } from '../abstractStores/DownloadLabels';
import { subscribeToBroadcastChannel } from '../abstractStores/channels';
import { CommonBankruptcyAttorneyPath } from '../../../pages/reference/CommonBankruptcyAttorneys/routes';
import { DeleteAPI } from '../abstractStores/interfaces';
import { IListOption } from '../../interfaces/IListOption';

class DefineStore {
    storeName = 'CommonBankruptcyAttorneyStore';
    itemName = 'attorney';
    broadcastChannel = new BroadcastChannel('commonBankruptcyAttorney');
    routeOnDelete = CommonBankruptcyAttorneyPath.List;
    downloadLabelsAPI = attorneyAPI.downloadLabels;
    registry = new Map<string, ICommonBankruptcyAttorney>();
    loadListAPI = attorneyAPI.getList;
    getItemAPI = attorneyAPI.getAttorney;
    createItemAPI = attorneyAPI.create;
    updateItemAPI = attorneyAPI.update;
    deleteItemAPI = attorneyAPI.delete;
}

export default class CommonBankruptcyAttorneyStore extends addAbstractStore(
    addDownloadLabels(DefineStore)
) {
    constructor(editPermissions: boolean) {
        super();
        this.setEditPermission(editPermissions);
        makeAutoObservable(this);
        subscribeToBroadcastChannel<ICommonBankruptcyAttorneyFormData>(this);
    }

    get attorneyList(): ICommonBankruptcyAttorney[] {
        return this.list;
    }

    get attorneyListOptions(): IListOption[] {
        const list: IListOption[] = [];
        this.registry.forEach((attorney) => {
            list.push({
                value: attorney.id,
                label: attorney.name
            });
        });
        return list;
    }

    loadAttorneys = async (): Promise<void> => {
        await this.loadList();
    };

    getAttorney = async (
        id: string
    ): Promise<ICommonBankruptcyAttorney | undefined> => {
        return await this.getItem(id);
    };

    createAttorney = async (
        data: ICommonBankruptcyAttorneyFormData
    ): Promise<ICommonBankruptcyAttorney | undefined> => {
        return await this.createItem(data);
    };

    updateAttorney = async (
        data: ICommonBankruptcyAttorneyFormData,
        id: string
    ): Promise<ICommonBankruptcyAttorney | undefined> => {
        return await this.updateItem(data, id);
    };

    deleteAttorney = async (data: DeleteAPI) => {
        this.deleteItem(data);
    };
}
