import { makeAutoObservable, onBecomeObserved, toJS } from 'mobx';
import Debug from 'debug';
import { IListOption } from '../../interfaces/IListOption';
import listsAPI from "../../api/lists"
import { ReactSubjurisdictionListModel } from '../../../TypeScript/ReactSubjurisdictionListModel';
const log = Debug('app:stores:MassMailingCommonStore');

export default class CommonStore {
    holdsList: IListOption[] = [];
    propertyTypesList: IListOption[] = [];
    loading = false;
    updating = false;
    subjurisdictionRegistery = new Map<string, ReactSubjurisdictionListModel[]>();

    constructor() {
        makeAutoObservable(this);
        onBecomeObserved(
            this,
            'holdsList',
            this.loadHoldsList
        );
        onBecomeObserved(
            this,
            'propertyTypesList',
            this.loadPropertyTypesList
        );
    }

    getSubjursdictionList = async (jurisdictionId: string): Promise<ReactSubjurisdictionListModel[]> => {
        if (this.subjurisdictionRegistery.has(jurisdictionId)) {
            return this.subjurisdictionRegistery.get(jurisdictionId) as ReactSubjurisdictionListModel[];
        }
        const list = await this.loadSubjurisdictionList(jurisdictionId);
        log("subjurisdictionList", list);
        this.subjurisdictionRegistery.set(jurisdictionId, list);
        return list;
    }

    getDataLoadsList = async (jurisdictionId: string): Promise<IListOption[]> => {
        try {
            const list = await listsAPI.getDataloadsForJurisdiction(jurisdictionId);
            return list;
        } catch (error) {
            log(error);
            return [];
        }
    }

    loadSubjurisdictionList = async (jurisdictionId: string): Promise<ReactSubjurisdictionListModel[]> => {
        try {
            const list = await listsAPI.getSubjurisdictionsForJurisdiction(jurisdictionId);
            this.subjurisdictionRegistery.set(jurisdictionId, list);
            return list;
        } catch (error) {
            log(error);
            return [];
        }
    }

    loadHoldsList = async () => {
        this.loading = true;
        if (this.holdsList.length > 0) return;
        try {
            const list = await listsAPI.getHolds();
            this.holdsList = list;
            this.loading = false;
        } catch (error) {
            log(error);
            this.loading = false;
        }
    };

    loadPropertyTypesList = async () => {
        this.loading = true;
        try {
            const list = await listsAPI.getPropertyTypes();
            this.propertyTypesList = list;
            this.loading = false;
        } catch (error) {
            log(error);
            this.loading = false;
        }
    }
}
