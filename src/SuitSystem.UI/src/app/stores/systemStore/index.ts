import { makeAutoObservable, onBecomeObserved, toJS } from 'mobx';
import { StringListModel as SaleSearchHelp } from '../../../TypeScript/ListsController.GetSaleSearchHelp.response';
import { StringListModel as SettingSearchHelp } from '../../../TypeScript/ListsController.GetSettingSearchHelp.response';
import { ListModel as SuitList } from '../../../TypeScript/ListsController.GetSuitTypes.response';
import { SystemSettings } from '../../../TypeScript/ListsController.GetSystemSettings.response';
import { convertListItemToListOption } from '../../../components/Form/utils';
import systemApi from '../../api/system';
import { IListOption } from '../../interfaces/IListOption';
import { SUIT_TYPES } from './defaults';
import Debug from 'debug';
import { MOCK_Alert } from '../../../mocks/constants';
const log = Debug('SystemStore');
export default class SystemStore {
    settings: SystemSettings = {
        IsTestServer: false,
        EFilingIsEnabled: false,
        Alert: MOCK_Alert
    };
    saleSearchTerms: SaleSearchHelp = { Values: [], Alert: MOCK_Alert };
    loadingSaleSearchTerms = false;
    settingSearchTerms: SettingSearchHelp = { Values: [], Alert: MOCK_Alert };
    loadingSettingSearchTerms = false;
    suitList = SUIT_TYPES;
    loadingSuitTypes = false;
    disableNavigation = false;

    constructor() {
        makeAutoObservable(this);
        this.loadSaleSearchHelp();
        this.loadSettingSearchHelp();
        onBecomeObserved(this, 'suitList', this.getSuitTypeList);
        onBecomeObserved(this, 'settings', this.getSettings);
    }

    get suitTypeList(): IListOption[] {
        return toJS(convertListItemToListOption(this.suitList.Values));
    }

    get saleSearchHelpList(): string[] {
        return this.saleSearchTerms ? toJS(this.saleSearchTerms.Values) : [];
    }

    get settingSearchHelpList(): string[] {
        return this.settingSearchTerms
            ? toJS(this.settingSearchTerms?.Values)
            : [];
    }

    loadSaleSearchHelp = async () => {
        this.loadingSaleSearchTerms = true;
        try {
            const saleSearchHelp = await systemApi.getSaleSearchHelp();
            this.setSaleSearchHelp(saleSearchHelp);
            this.loadingSaleSearchTerms = false;
        } catch (error) {
            this.loadingSaleSearchTerms = false;
        }
    };

    loadSettingSearchHelp = async () => {
        this.loadingSettingSearchTerms = true;
        try {
            const settingSearchHelp = await systemApi.getSettingSearchHelp();
            this.setSettingSearchHelp(settingSearchHelp);
            this.loadingSettingSearchTerms = false;
        } catch (error) {
            this.loadingSettingSearchTerms = false;
        }
    };

    getSettings = async () => {
        try {
            const settings = await systemApi.getSystemSettings();
            this.setSettings(settings);
        } catch (error) {
            log(error);
        }
    };

    getSuitTypeList = async () => {
        try {
            this.loadingSuitTypes = true;
            const suitList = await systemApi.getSuitTypes();
            this.setSuitList(suitList);
            this.loadingSuitTypes = false;
        } catch (error) {
            log(error);
            this.loadingSuitTypes = false;
        }
    };

    setDisableNavigation = (disable: boolean) => {
        this.disableNavigation = disable;
    };

    private setSettings = (settings: SystemSettings) => {
        this.settings = settings;
    };

    private setSaleSearchHelp = (saleSearchHelp: SaleSearchHelp) => {
        this.saleSearchTerms = saleSearchHelp;
    };

    private setSettingSearchHelp = (settingSearchHelp: SettingSearchHelp) => {
        this.settingSearchTerms = settingSearchHelp;
    };

    private setSuitList = (suitList: SuitList) => {
        this.suitList = suitList;
    };
}
