import makeAutoObservable from 'mobx-store-inheritance'

import { AlertType } from '../../interfaces/AlertType';
import { IPacer } from '../../../pages/reference/PacerNames/interfaces';
import PacerAPI from '../../api/referencePages/pacerNames';
import { IPacerFormData } from '../../../pages/reference/PacerNames/Edit/interfaces';
import { IBroadcastChannel } from '../../interfaces/IBroadcastChannel';
import { subscribeToBroadcastChannel } from '../abstractStores/channels';
import { addAbstractStore } from '../abstractStores/AbstractStore';
import { PacerNamePath } from '../../../pages/reference/PacerNames/routes';
import { DeleteAPI } from '../abstractStores/interfaces';

class DefineStore {
    storeName = 'PacerNamesStore';
    itemName = 'pacer names';
    broadcastChannel = new BroadcastChannel('pacerNames');
    routeOnDelete = PacerNamePath.List;
    registry = new Map<string, IPacer>();
    loadListAPI = PacerAPI.list;
    getItemAPI = PacerAPI.get;
    createItemAPI = PacerAPI.create;
    updateItemAPI = PacerAPI.update;
    deleteItemAPI = PacerAPI.delete;
}

export default class PacerNameStoreextends extends addAbstractStore(
    DefineStore
) {

    constructor(editPermissions: boolean) {
        super();
        this.setEditPermission(editPermissions);
        makeAutoObservable(this);
        subscribeToBroadcastChannel<IPacerFormData>(this);
    }

    get pacerList() {
        return this.list;
    }

    getPacer = async (id: string): Promise<IPacer | undefined> => {
       return await this.getItem(id);
    };

    createPacer = async (data: IPacerFormData): Promise<IPacer | undefined> => {
        return await this.createItem(data);
    };

    updatePacer = async (
        data: IPacerFormData,
        id: string
    ): Promise<IPacer | undefined> => {
        return await this.updateItem(data, id);
    };

    deletePacer = async (data: DeleteAPI) => {
        this.deleteItem(data);
    };
}
