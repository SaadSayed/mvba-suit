import Debug from 'debug';
import { makeAutoObservable, onBecomeObserved, runInAction, toJS } from 'mobx';
import commonAPI from '../../api/common';
import listsAPI from '../../api/lists';
import { COUNTY_LIST } from '../../constants/COUNTY_LIST';
import { COUNTY_WITH_COURTS_LIST } from '../../constants/COUNTY_WITH_COURTS_LIST';
import { COURT_TYPES } from '../../constants/COURT_TYPE';
import { IListOption } from '../../interfaces/IListOption';
import { findListOption } from '../../utilities/listOption/findListOption';
const log = Debug('app:stores:commonStore');

// For now we are not going to make an API call to get these lists.
export default class CommonStore {
    counties = COUNTY_LIST;
    countiesWithCourts = COUNTY_WITH_COURTS_LIST;
    courtTypes = COURT_TYPES;
    // CourtLists are County Specific. Consider moving this list to a UI store.
    currentCourtList: IListOption[] = [];
    // UI state
    selectedCounty: IListOption | undefined;
    selectedCourtType: IListOption | undefined;
    selectedCourtNumber: IListOption | undefined;

    // Common Lists
    jurisdictionsList: IListOption[] = [];
    propertyTypesList: IListOption[] = [];
    isCourtListLoading = false;
    loading = false;

    constructor() {
        makeAutoObservable(this);
         // Load lists when observed for the first time.
        onBecomeObserved(this, 'jurisdictionsList', () => {
            this.loadJurisdictions();
        });
        onBecomeObserved(this, 'propertyTypesList', this.loadPropertyTypesList);
    }

    get countyList(): IListOption[] {
        return toJS(this.counties);
    }

    get countyWithCourtsList(): IListOption[] {
        return toJS(this.countiesWithCourts);
    }

    get courtTypeList(): IListOption[] {
        return toJS(this.courtTypes);
    }

    get courtList(): IListOption[] {
        return toJS(this.currentCourtList);
    }

    getCountyById = (id: string): IListOption | undefined => {
        return findListOption(id, this.counties);
    };

    getCourtTypeById = (id: string): IListOption | undefined => {
        return findListOption(id, this.courtTypes);
    };

    getCourtNumberById = async (id: string) => {
        if (this.currentCourtList.length > 0) {
            return findListOption(id, this.countiesWithCourts);
        } else if (this.selectedCounty && this.selectedCourtType) {
            const list = await this.getCourtsListByCountyandType(
                this.selectedCounty.value,
                this.selectedCourtType.value
            );
            return findListOption(id, list);
        }
        return undefined;
    };

    setSelectedCounty = (id?: string) => {
        if (id) {
            this.selectedCounty = this.getCountyById(id);
        } else {
            this.selectedCounty = undefined;
        }
    };

    setSelectedCourtType = (id?: string) => {
        if (id) {
            this.selectedCourtType = this.getCourtTypeById(id);
        } else {
            this.selectedCourtType = undefined;
        }
    };

    setSelectedCourtNumber = async (id?: string) => {
        if (id) {
            this.selectedCourtNumber = await this.getCourtNumberById(id);
        } else {
            // clear the court number and current list.
            this.selectedCourtNumber = undefined;
            this.currentCourtList = [];
        }
    };

    getCourtsListByCountyandType = async (
        county: string,
        courtType: string
    ): Promise<IListOption[]> => {
        // TODO consider storing the court list in the store.
        this.isCourtListLoading = true;
        try {
            const list = await commonAPI.getCourtListByCountyAndCourtType({
                SelectedCountyKey: county,
                SelectedCourtType: courtType
            });
            runInAction(() => {
                this.currentCourtList = list;
            });
            this.isCourtListLoading = false;
            return list;
        } catch (error) {
            log('getCourtsByCountyandType:error: ', error);
            this.isCourtListLoading = false;
            return [];
        }
    };


    loadJurisdictions = async () => {
        if (this.jurisdictionsList.length > 0) {
            return; // Already loaded
        }
        try {
            const jurisdictions = await commonAPI.getJurisdictions();
            runInAction(() => {
                this.jurisdictionsList = jurisdictions;
            });
        } catch (error) {
            log('loadJurisdictions:error: ', error);
        }
    };

    loadPropertyTypesList = async () => {
        if (this.propertyTypesList.length > 0) {
            return; // Already loaded
        }
        try {
            const list = await listsAPI.getPropertyTypes();
            this.propertyTypesList = list;
            this.loading = false;
        } catch (error) {
            log(error);
        }
    };
}
