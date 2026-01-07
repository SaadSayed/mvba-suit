import makeAutoObservable from 'mobx-store-inheritance';
import { ICommonBankruptcyAttorneyFormData } from '../../../pages/reference/CommonBankruptcyAttorneys/Edit/interfaces';
import { ICommonBankruptcyAttorney } from '../../../pages/reference/CommonBankruptcyAttorneys/interface';
import attorneyAPI from '../../api/attorneyMVBA';
import { addAbstractStore } from '../abstractStores/AbstractStore';
import { subscribeToBroadcastChannel } from '../abstractStores/channels';
import { CommonBankruptcyAttorneyPath } from '../../../pages/reference/CommonBankruptcyAttorneys/routes';
import { DeleteAPI } from '../abstractStores/interfaces';
import { IListOption } from '../../interfaces/IListOption';
import { IMVBAAttorney } from './interfaces';
import { toJS } from 'mobx';

class DefineStore {
    storeName = 'MVBAAttorneyStore';
    itemName = 'attorney';
    broadcastChannel = new BroadcastChannel('mbvaAttorney');
    routeOnDelete = CommonBankruptcyAttorneyPath.List;
    registry = new Map<string, ICommonBankruptcyAttorney>();
    loadListAPI = attorneyAPI.getList;
    getItemAPI = attorneyAPI.get;
    createItemAPI = () => Promise.resolve();
    updateItemAPI = () => Promise.resolve();
    deleteItemAPI = () => Promise.resolve();
}

export default class MVBAAttorneyStore extends addAbstractStore(DefineStore) {
    constructor() {
        super();
        makeAutoObservable(this);
        this.loadList();
        subscribeToBroadcastChannel(this);
    }

    get attorneyList(): IMVBAAttorney[] {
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

    getAttorney = async (id: string): Promise<IMVBAAttorney | undefined> => {
        return await this.getItem(id);
    };

    createAttorney = async (
        data: ICommonBankruptcyAttorneyFormData
    ): Promise<IMVBAAttorney | undefined> => {
        return await this.createItem(data);
    };

    updateAttorney = async (
        data: ICommonBankruptcyAttorneyFormData,
        id: string
    ): Promise<IMVBAAttorney | undefined> => {
        return await this.updateItem(data, id);
    };

    deleteAttorney = async (data: DeleteAPI) => {
        this.deleteItem(data);
    };
}
