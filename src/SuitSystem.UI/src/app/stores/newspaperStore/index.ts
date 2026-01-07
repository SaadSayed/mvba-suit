import makeAutoObservable from 'mobx-store-inheritance';
import { INewspaperFormData } from '../../../pages/reference/Newspapers/Edit/validation';
import { Request } from '../../../TypeScript/NewspapersController.Create.request';
import newspaperAPI from '../../api/referencePages/newspapers';
import { INewspaper } from '../../../pages/reference/Newspapers/INewspaper';
import { IBroadcastChannel } from '../../interfaces/IBroadcastChannel';
import { addAbstractStore } from '../abstractStores/AbstractStore';
import { addDownloadLabels } from '../abstractStores/DownloadLabels';
import { subscribeToBroadcastChannel } from '../abstractStores/channels';
import { NewspaperRoutePath } from '../../../pages/reference/Newspapers/routes';
import { DeleteAPI } from '../abstractStores/interfaces';

class DefineStore {
    storeName = 'NewspaperStore';
    itemName = 'newspaper';
    broadcastChannel = new BroadcastChannel('newspaper');
    routeOnDelete = NewspaperRoutePath.ListNewspapers;
    downloadLabelsAPI = newspaperAPI.downloadPrintLabels;
    registry = new Map<string, INewspaper>();
    loadListAPI = newspaperAPI.getNewspaperList;
    getItemAPI = newspaperAPI.getNewspaper;
    createItemAPI = newspaperAPI.createNewNewspaper;
    updateItemAPI = newspaperAPI.updateNewspaper;
    deleteItemAPI = newspaperAPI.deleteMultiple;
}

export default class NewspaperStore extends addAbstractStore(
    addDownloadLabels(DefineStore)
) {
    constructor(canEdit: boolean) {
        super();
        this.setEditPermission(canEdit);
        makeAutoObservable(this);
        subscribeToBroadcastChannel<INewspaperFormData>(this);
    }

    get newspaperList() {
        return this.list;
    }

    getNewspaperById = async (id: string): Promise<INewspaper | undefined> => {
        return await this.getItem(id);
    };

    downloadPrintLabels = async (ids: string[]) => {
        this.downloadLabels(ids);
    };

    createNewspaper = async (
        data: INewspaperFormData
    ): Promise<INewspaper | undefined> => {
        return await this.createItem(data);
    };

    updateNewspaper = async (
        data: INewspaperFormData,
        id: string
    ): Promise<INewspaper | undefined> => {
        return await this.updateItem(data, id);
    };

    deleteNewspaper = async (id: string) => {
        this.deleteItem({ ids: [id] });
    };

    deleteMultipleNewspapers = async (data: DeleteAPI) => {
        this.deleteItem(data);
    };
}
