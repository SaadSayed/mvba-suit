import Debug from 'debug';
import makeAutoObservable from 'mobx-store-inheritance';
import { onBecomeObserved, runInAction, toJS } from 'mobx';
import { IAmountTypeFormData } from '../../../pages/reference/CoPlaintiffs/Edit/NewAmountType/interfaces';
import { CoPlaintiffFormData } from '../../../pages/reference/CoPlaintiffs/Edit/interfaces';
import coPlaintiffAPI from '../../api/referencePages/coPlaintiffs';
import {
    ICoPlaintiff,
    ICoPlaintiffAmountType,
    ICoPlaintiffListItem
} from '../../interfaces/ICoPlaintiff';
import { IListOption } from '../../interfaces/IListOption';
import { getCoPlaintiffTypesList } from '../../api/referencePages/coPlaintiffTypes/getCoPlaintiffTypeList';
import { CoPlaintiffRoutePath } from '../../../pages/reference/CoPlaintiffs/routes';
import { addAbstractStore } from '../abstractStores/AbstractStore';
import { addDownloadLabels } from '../abstractStores/DownloadLabels';
import { isCoPlaintiff } from './typegaurd';
import { subscribeToBroadcastChannel } from '../abstractStores/channels';
import { DeleteAPI } from '../abstractStores/interfaces';

const log = Debug('components:dataLayer:stores:CoPlaintiffStore');

class DefineStore {
    storeName = 'CoPlaintiffStore';
    itemName = 'co-plaintiff';
    broadcastChannel = new BroadcastChannel('co-plaintiff');
    routeOnDelete = CoPlaintiffRoutePath.ListCoPlaintiffs;
    downloadLabelsAPI = coPlaintiffAPI.downloadPrintLabels;
    registry = new Map<string, ICoPlaintiffListItem | ICoPlaintiff>();
    loadListAPI = coPlaintiffAPI.getList;
    getItemAPI = coPlaintiffAPI.get;
    createItemAPI = coPlaintiffAPI.create;
    updateItemAPI = coPlaintiffAPI.update;
    deleteItemAPI = coPlaintiffAPI.deleteMultiple;
}

export default class CoPlaintiffStore extends addAbstractStore(
    addDownloadLabels(DefineStore)
) {
    coPlaintiffTypes: IListOption[] = [];
    loadingAmountTypes = false;

    constructor(canEdit: boolean) {
        super();
        this.setEditPermission(canEdit);
        if (canEdit) {
            makeAutoObservable(this);
            onBecomeObserved(
                this,
                'coPlaintiffTypeList',
                this.loadCoPlaintiffTypes
            );
            subscribeToBroadcastChannel(this);
        }
    }

    get coPlaintiffList(): ICoPlaintiffListItem[] {
        return this.list;
    }

    get coPlaintiffTypeList() {
        if (this.coPlaintiffTypes.length === 0) {
            this.loadCoPlaintiffTypes();
            return [];
        } else {
            return toJS(this.coPlaintiffTypes);
        }
    }

    loadCoPlaintiffTypes = async () => {
        log('loadCoPlaintiffTypes');
        const list = await getCoPlaintiffTypesList();
        log('loadCoPlaintiffTypes list: ', list);
        if (list && list.length > 0) {
            this.coPlaintiffTypes = list;
        }
    };

    getCoPlaintiffById = async (
        id: string
    ): Promise<ICoPlaintiff | undefined> => {
        this.loadingAmountTypes = true;
        const item = await this.getItem(id, { isCorrectType: isCoPlaintiff });
        this.loadingAmountTypes = false;
        return item;
    };

    createCoPlaintiff = async (
        data: CoPlaintiffFormData
    ): Promise<ICoPlaintiff | undefined> => {
        return await this.createItem(data);
    };

    updateCoPlaintiff = async (
        data: CoPlaintiffFormData,
        id: string
    ): Promise<ICoPlaintiff | undefined> => {
        return await this.updateItem(data, id);
    };

    deleteMultipleCoPlaintiffs = async (data: DeleteAPI) => {
        await this.deleteItem(data);
    };

    deleteCoPlaintiff = async (id: string) => {
        await this.deleteItem({ ids: [id] });
    };

    createAmountType = async (
        data: IAmountTypeFormData,
        coPlaintiffId: string
    ): Promise<ICoPlaintiffAmountType | undefined> => {
        log('createAmountType: ', data, coPlaintiffId);
        this.loadingAmountTypes = true;
        try {
            const updated = await coPlaintiffAPI.createAmountType(
                data,
                coPlaintiffId
            );

            runInAction(() => {
                this.setAmountType(coPlaintiffId, updated);
                this.loadingAmountTypes = false;
            });
            this.broadcastMessage({
                message: 'create',
                id: coPlaintiffId
            });
            return updated;
        } catch (error) {
            log('error: ', error);
            this.loadingAmountTypes = false;
        }
    };

    updateAmountType = async (
        data: IAmountTypeFormData,
        amountTypeId: string,
        coPlaintiffId: string
    ): Promise<ICoPlaintiffAmountType | undefined> => {
        this.loadingAmountTypes = true;
        try {
            const updated = await coPlaintiffAPI.updateAmountType(
                data,
                amountTypeId
            );

            runInAction(() => {
                this.setAmountType(coPlaintiffId, updated);
                this.loadingAmountTypes = false;
            });
            this.broadcastMessage({
                message: 'update',
                id: coPlaintiffId
            });
            return updated;
        } catch (error) {
            log('error: ', error);
            this.loadingAmountTypes = false;
        }
    };

    setAmountType = async (id: string, amountType: ICoPlaintiffAmountType) => {
        const coPlaintiff = await this.getCoPlaintiffById(id);
        if (coPlaintiff) {
            const index = coPlaintiff.amountTypes.findIndex(
                (c) => c.id === amountType.id
            );
            if (index > -1) {
                coPlaintiff.amountTypes[index] = amountType;
                this.setItemToRegistry(coPlaintiff);
            } else {
                coPlaintiff.amountTypes.push(amountType);
                this.setItemToRegistry(coPlaintiff);
            }
        }
    };
}
