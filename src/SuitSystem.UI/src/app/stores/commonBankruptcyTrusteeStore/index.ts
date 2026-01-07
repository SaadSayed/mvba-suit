import makeAutoObservable from 'mobx-store-inheritance';
import trusteeAPI from '../../api/referencePages/CommonBankruptcyTrustees';
import { ICommonBankruptcyAttorneyFormData } from '../../../pages/reference/CommonBankruptcyAttorneys/Edit/interfaces';
import { ICommonBankruptcyTrustee } from '../../../pages/reference/CommonBankruptcyTrustees/interfaces';
import { ICommonBankruptcyTrusteeFormData } from '../../../pages/reference/CommonBankruptcyTrustees/Edit/interfaces';
import { IBroadcastChannel } from '../../interfaces/IBroadcastChannel';
import { addAbstractStore } from '../abstractStores/AbstractStore';
import { addDownloadLabels } from '../abstractStores/DownloadLabels';
import { subscribeToBroadcastChannel } from '../abstractStores/channels';
import { CommonBankruptcyTrusteePath } from '../../../pages/reference/CommonBankruptcyTrustees/routes';
import { DeleteAPI } from '../abstractStores/interfaces';
import { IListOption } from '../../interfaces/IListOption';

class DefineStore {
    storeName = 'CommonBankruptcyTrusteeStore';
    itemName = 'trustee';
    broadcastChannel = new BroadcastChannel('commonBankruptcyTrustee');
    routeOnDelete = CommonBankruptcyTrusteePath.List;
    downloadLabelsAPI = trusteeAPI.downloadLabels;
    registry = new Map<string, ICommonBankruptcyTrustee>();
    loadListAPI = trusteeAPI.getList;
    getItemAPI = trusteeAPI.getTrustee;
    createItemAPI = trusteeAPI.create;
    updateItemAPI = trusteeAPI.update;
    deleteItemAPI = trusteeAPI.delete;
}

export default class CommonBankruptcyTrusteeStore extends addAbstractStore(
    addDownloadLabels(DefineStore)
) {
    constructor(editPermissions: boolean) {
        super();
        this.setEditPermission(editPermissions);
        makeAutoObservable(this);
        subscribeToBroadcastChannel<ICommonBankruptcyTrusteeFormData>(this);
    }

    get trusteeList() {
        return this.list;
    }

    get trusteesListOptions(): IListOption[] {
        const list: IListOption[] = [];
        this.registry.forEach((trustee) => {
            list.push({
                value: trustee.id,
                label: trustee.name
            });
        });
        return list;
    }

    getTrustee = async (
        id: string
    ): Promise<ICommonBankruptcyTrustee | undefined> => {
        return await this.getItem(id);
    };

    createTrustee = async (
        data: ICommonBankruptcyTrusteeFormData
    ): Promise<ICommonBankruptcyTrustee | undefined> => {
        return await this.createItem(data);
    };

    updateTrustee = async (
        data: ICommonBankruptcyAttorneyFormData,
        id: string
    ): Promise<ICommonBankruptcyTrustee | undefined> => {
        return await this.updateItem(data, id);
    };

    deleteTrustee = async (data: DeleteAPI) => {
        this.deleteItem(data);
    };
}
