
import { getClaimAgent } from "./getClaimAgent";
import { getClaimAgentList } from "./getClaimAgentList";
import { createClaimAgent } from "./createClaimAgent";
import { updateClaimAgent } from "./updateClaimAgent";
import { deleteClaimAgents } from "./deleteClaimAgents";
import { downloadPrintLabels } from "./downloadPrintLabels";

export default {
    list: getClaimAgentList,
    get: getClaimAgent,
    create: createClaimAgent,
    update: updateClaimAgent,
    delete: deleteClaimAgents,
    downloadLabel: downloadPrintLabels
}