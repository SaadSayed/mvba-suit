import Debug from 'debug';
import { makeAutoObservable, runInAction, toJS } from 'mobx';
import { Request as CreateRequest } from '../../../TypeScript/HoldsController.Create.request';
import { Request as UpdateRequest } from '../../../TypeScript/HoldsController.Update.request';
import holdsAPI from '../../api/holds';

import { IHold, IHoldListItem } from '../../interfaces/IHold';
import { IHoldEditForm } from '../../../pages/reference/admin/Holds/Edit/interfaces';
import { getNewSortOrder } from '../utils';
import { IBroadcastChannel } from '../../interfaces/IBroadcastChannel';
import { sub } from 'date-fns';
import { subscribeHolds } from './channels';

const log = Debug('components:dataLayer:stores:clerkStore');

const typeGuardHold = (hold: IHoldListItem | IHold): hold is IHoldListItem => {
    return (hold as IHold).description !== undefined;
};

export default class HoldStore {
    holdsRegistry = new Map<string, IHoldListItem | IHold>();
    loadingInitial = false;
    loading = false;
    isDownloadingLabels = false;
    broadcastChannel = new BroadcastChannel('holds');

    constructor() {
        makeAutoObservable(this);
        subscribeHolds(this);
    }

    get holdsList() {
        return Array.from(this.holdsRegistry.values());
    }

    broadcastMessage = (msg: IBroadcastChannel<IHoldEditForm>) => {
        this.broadcastChannel.postMessage({
            message: msg.message,
            data: msg.data,
            id: msg.id
        });
    };

    broadcastUnsubscribe = () => {
        this.broadcastChannel.close();
    };

    getHoldById = async (id: string) => {
        const hold = this.loadHold(id);
        return toJS(hold);
    };

    loadHoldList = async () => {
        this.setLoadingInitial(true);
        try {
            const holdList = await holdsAPI.getList();
            holdList.forEach((hold) => {
                this.setHold(hold);
            });
            this.setLoadingInitial(false);
        } catch (error) {
            log(error);
            this.setLoadingInitial(false);
        }
    };

    get holdIdList() {
        const arr = Array.from(this.holdsRegistry.values());
        if (arr.length === 0) return [];
        return arr.map((obj) => obj.id);
    }

    loadHold = async (id: string): Promise<IHold | undefined> => {
        this.setLoadingInitial(true);
        const hold = this.getHold(id);
        if (hold && typeGuardHold(hold)) {
            log('hold already exists in the store');
            this.setLoadingInitial(false);
            return toJS(hold as IHold);
        } else {
            try {
                const response = await holdsAPI.get(id);
                if (response) {
                    runInAction(() => {
                        this.setHold(response);
                    });
                }
                this.setLoadingInitial(false);
                return response;
            } catch (error) {
                log(error);
                this.setLoadingInitial(false);
            }
        }
    };

    setSortOrder = async (fromIndex: number, toIndex: number) => {
        log('sort order', fromIndex, toIndex);
        const idList = this.holdIdList;

        const newSortArr = getNewSortOrder(fromIndex, toIndex, idList);
        if (!newSortArr) return;
        log('new sort order', newSortArr);
        try {
            await holdsAPI.setSortOrder({ idList: newSortArr });
            this.resetAndLoad();
        } catch (error) {
            log(error);
        }
    };

    resetAndLoad = async () => {
        this.holdsRegistry.clear();
        this.loadingInitial = false;
        await this.loadHoldList();
    };

    createHold = async (data: IHoldEditForm): Promise<IHold | undefined> => {
        this.loading = true;
        const request = {
            Name: data.Name,
            HoldCode: data.HoldCode,
            ReportingOnly: data.ReportingOnly,
            Description: data.Description,
            IsDataload: data.IsDataload,
            Priority: data.Priority ?? ''
        } as CreateRequest;

        try {
            const hold = await holdsAPI.create(request);
            this.setHold(hold);
            this.broadcastMessage({ message: 'create' });
            return hold;
        } catch (error) {
            log('error: ', error);
        } finally {
            this.loading = false;
        }
    };

    updateHold = async (
        data: IHoldEditForm,
        id: string
    ): Promise<IHold | undefined> => {
        this.loading = true;
        const request = {
            Id: id,
            Name: data.Name,
            HoldCode: data.HoldCode,
            ReportingOnly: data.ReportingOnly,
            Description: data.Description,
            IsDataload: data.IsDataload,
            Priority: data.Priority ?? ''
        } as UpdateRequest;

        try {
            const hold = await holdsAPI.update(request);

            this.setHold(hold);
            this.broadcastMessage({ message: 'update', id, data });
            return hold;
        } catch (error) {
            log(error);
        } finally {
            this.loading = false;
        }
    };

    setLoadingInitial = (state: boolean) => {
        this.loadingInitial = state;
    };

    private setHold = (hold: IHoldListItem | IHold) => {
        this.holdsRegistry.set(hold.id, hold);
    };

    private getHold = (id: string) => {
        return this.holdsRegistry.get(id);
    };
}
