
import makeAutoObservable from 'mobx-store-inheritance'
import { IClerkFormData } from '../../../pages/reference/Clerks/Edit/interfaces';
import clerkAPI from '../../api/referencePages/clerks';
import { IClerk } from '../../interfaces/IClerk';
import { IBroadcastChannel } from '../../interfaces/IBroadcastChannel';
import { addAbstractStore } from '../abstractStores/AbstractStore';
import { addDownloadLabels } from '../abstractStores/DownloadLabels';
import { subscribeToBroadcastChannel } from '../abstractStores/channels';
import { ClerkRoutePath } from '../../../pages/reference/Clerks/routes';
import { DeleteAPI } from '../abstractStores/interfaces';

class DefineStore {
    storeName = 'ClerkStore';
    itemName = 'clerk';
    broadcastChannel = new BroadcastChannel('clerks');
    routeOnDelete = ClerkRoutePath.Clerks;
    downloadLabelsAPI = clerkAPI.downloadPrintLabels;
    registry = new Map<string, IClerk>();
    loadListAPI = clerkAPI.getClerkList;
    getItemAPI = clerkAPI.getClerk;
    createItemAPI = clerkAPI.createClerk;
    updateItemAPI = clerkAPI.updateClerk;
    deleteItemAPI = clerkAPI.deleteMultipleClerks;
}

export default class ClerkStore extends addAbstractStore(
    addDownloadLabels(DefineStore)
) {

    constructor(canEdit: boolean) {
        super();
        this.data.canEdit = canEdit;
        makeAutoObservable(this);
        subscribeToBroadcastChannel<IClerkFormData>(this);
    }

    get clerkList() {
        return this.list;
    }

    getClerkById = async (id: string): Promise<IClerk | undefined> => {
       return await this.getItem(id);
    };

    deleteClerk = async (id: string) => {
        this.deleteItem({ ids: [id]});
    };

    deleteMultipleClerks = async (data: DeleteAPI) => {
        this.deleteItem(data);
    };

    downloadPrintLabels = async (ids: string[]) => {
       this.downloadLabels(ids);
    };

    createClerk = async (data: IClerkFormData): Promise<IClerk | undefined> => {
       return await this.createItem(data);
    };

    updateClerk = async (
        data: IClerkFormData,
        id: string
    ): Promise<IClerk | undefined> => {
        return await this.updateItem(data, id);
    };
}
