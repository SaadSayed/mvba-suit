import makeAutoObservable from 'mobx-store-inheritance'
import courtsAPI from '../../api/referencePages/BankruptcyCourts';
import { IBankruptcyCourt } from '../../../pages/reference/BankruptcyCourt/interfaces';
import { IBankruptcyCourtFormData } from '../../../pages/reference/BankruptcyCourt/Edit/interfaces';
import { IBroadcastChannel } from '../../interfaces/IBroadcastChannel';
import { addAbstractStore } from '../abstractStores/AbstractStore';
import { subscribeToBroadcastChannel } from '../abstractStores/channels';
import { BankruptcyCourtPath } from '../../../pages/reference/BankruptcyCourt/routes';
import { DeleteAPI } from '../abstractStores/interfaces';
import { IListOption } from '../../interfaces/IListOption';
import { onBecomeObserved } from 'mobx';
class DefineStore {
    storeName = 'BankruptcyCourtStore';
    itemName = 'court';
    broadcastChannel = new BroadcastChannel('bankruptcyCourt');
    routeOnDelete = BankruptcyCourtPath.List;
    registry = new Map<string, IBankruptcyCourt>();
    loadListAPI = courtsAPI.list;
    getItemAPI = courtsAPI.get;
    createItemAPI = courtsAPI.create;
    updateItemAPI = courtsAPI.update;
    deleteItemAPI = courtsAPI.delete;
}

export default class BankruptcyCourtStoreextends extends addAbstractStore(
    DefineStore
) {

    constructor(editPermissions: boolean) {
        super();
        this.setEditPermission(editPermissions);
        makeAutoObservable(this);
        subscribeToBroadcastChannel<IBankruptcyCourtFormData>(this);
        onBecomeObserved(this, 'listOptionList', this.loadList);
    }

    get courtList() {
        return this.list;
    }

    get listOptionList(): IListOption[] {
        const courts = Array.from(this.registry.values());
        courts.sort((a, b) => {
            if (a.state.label === 'Texas' && b.state.label !== 'Texas') return -1;
            if (a.state.label !== 'Texas' && b.state.label === 'Texas') return 1;
            return 0;
        });
        return courts.map((court: IBankruptcyCourt) => ({
            label: `${court.state.label}: ${court.district} District, ${court.division} Division `,
            value: court.id
        }));    
    }

    getCourt = async (id: string): Promise<IBankruptcyCourt | undefined> => {
       return await this.getItem(id);
    };

    createCourt = async (
        data: IBankruptcyCourtFormData
    ): Promise<IBankruptcyCourt | undefined> => {
         return await this.createItem(data);
    };

    updateCourt = async (
        data: IBankruptcyCourtFormData,
        id: string
    ): Promise<IBankruptcyCourt | undefined> => {
        return await this.updateItem(data, id);
    };

    deleteCourt = async (data: DeleteAPI) => {
        this.deleteItem(data);
    };
}
