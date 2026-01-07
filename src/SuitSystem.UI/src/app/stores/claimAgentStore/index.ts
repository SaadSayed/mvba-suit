import makeAutoObservable from 'mobx-store-inheritance';
import { ClaimAgentsPath } from '../../../pages/reference/claimsAgents/routes';
import ClaimAgentsAPI from '../../api/referencePages/ClaimsAgents';
import { IClaimAgent } from '../../../pages/reference/claimsAgents/interfaces';
import { addAbstractStore } from '../abstractStores/AbstractStore';
import { addDownloadLabels } from '../abstractStores/DownloadLabels';
import { subscribeToBroadcastChannel } from '../abstractStores/channels';
import { IClaimAgentFormData } from '../../../pages/reference/claimsAgents/Edit/interfaces';
import { DeleteAPI } from '../abstractStores/interfaces';
import { IListOption } from '../../interfaces/IListOption';

class DefineStore {
    storeName = 'ClaimAgentStore';
    itemName = 'claim agent';
    broadcastChannel = new BroadcastChannel('claimAgent');
    routeOnDelete = ClaimAgentsPath.List;
    downloadLabelsAPI = ClaimAgentsAPI.downloadLabel;
    registry = new Map<string, IClaimAgent>();
    loadListAPI = ClaimAgentsAPI.list;
    getItemAPI = ClaimAgentsAPI.get;
    createItemAPI = ClaimAgentsAPI.create;
    updateItemAPI = ClaimAgentsAPI.update;
    deleteItemAPI = ClaimAgentsAPI.delete;
}

export default class ClaimAgentStore extends addAbstractStore(
    addDownloadLabels(DefineStore)
) {
    constructor(editPermissions: boolean) {
        super();
        this.setEditPermission(editPermissions);
        makeAutoObservable(this);
        subscribeToBroadcastChannel<IClaimAgentFormData>(this);
    }

    get claimAgentList(): IClaimAgent[] {
        return this.list;
    }

    get claimsAgentListOptions(): IListOption[] {
        return this.claimAgentList.map((agent: IClaimAgent) => ({
            label: agent.agentName,
            value: agent.id
        }));
    }

    getClaimAgent = async (id: string): Promise<IClaimAgent | undefined> => {
        return await this.getItem(id);
    };

    createClaimAgent = async (
        data: IClaimAgentFormData
    ): Promise<IClaimAgent | undefined> => {
        return await this.createItem(data);
    };

    updateClaimAgent = async (
        data: IClaimAgentFormData,
        id: string
    ): Promise<IClaimAgent | undefined> => {
        return await this.updateItem(data, id);
    };

    deleteClaimAgent = async (data: DeleteAPI) => {
        await this.deleteItem(data);
    };
}
