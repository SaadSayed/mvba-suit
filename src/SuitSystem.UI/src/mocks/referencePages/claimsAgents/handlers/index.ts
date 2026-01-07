import { getClaimAgent } from "./getClaimAgent";
import { createClaimAgent } from "./createClaimAgent";
import { updateClaimAgent } from "./updateClaimAgent";
import { deleteClaimAgents } from "./deleteClaimAgents";
import { getClaimAgentList } from "./getClaimAgentList";

export default [
    createClaimAgent,
    updateClaimAgent,
    getClaimAgent,
    deleteClaimAgents,
    getClaimAgentList,
]