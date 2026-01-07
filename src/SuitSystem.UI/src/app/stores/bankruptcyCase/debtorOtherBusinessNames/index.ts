import makeAutoObservable from 'mobx-store-inheritance'
import { IDebtorOtherBusinessNames, IDebtorOtherBusinessNamesFormData } from "../../../../pages/Bankruptcy/DebtorOtherBusinessNames/interfaces";
import DebtorOtherBusinessNamesAPI from "../../../api/bankruptcy/debtorOtherBuisinessName"
import { addAbstractStore } from "../../abstractStores/AbstractStore";

class DefineStore {
    storeName = 'DebtorOtherBusinessNamesStore';
    itemName = 'debtor other business name';
    broadcastChannel = new BroadcastChannel('debtorOtherBusinessNames');
    routeOnDelete = '/bankruptcy';
    registry = new Map<string, IDebtorOtherBusinessNames>();
    loadListAPI = () => { console.error('DebtorOtherBusinessNamesStore loadListAPI not implemented') };
    getItemAPI = DebtorOtherBusinessNamesAPI.getNames;
    createItemAPI =  () => { console.error('DebtorOtherBusinessNamesStore createItemAPI not implemented') };
    updateItemAPI = DebtorOtherBusinessNamesAPI.updateNames;
    deleteItemAPI = () => { console.error('DebtorOtherBusinessNamesStore deleteItemAPI not implemented') };
}

export default class DebtorOtherBusinessNamesStore extends addAbstractStore(DefineStore) {
    constructor(editPermissions: boolean) {
        super();
        this.setEditPermission(editPermissions);
        makeAutoObservable(this);
    }

    getDebtorOtherBusinessNames = async (
        bankruptcyCaseId: string
    ): Promise<IDebtorOtherBusinessNames | undefined> => {
        return await this.getItem(bankruptcyCaseId);
    };

    updateDebtorOtherBusinessNames = async (
        data: IDebtorOtherBusinessNamesFormData,
        bankruptcyCaseId: string
    ): Promise<IDebtorOtherBusinessNames | undefined> => {
        return await this.updateItem(data, bankruptcyCaseId);
    };
}