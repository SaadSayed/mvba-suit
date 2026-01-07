import { IClaimAgent } from "../../../../../pages/reference/claimsAgents/interfaces";
import { CommonClaimsAgentReactModel } from "../../../../../TypeScript/CommonClaimsAgentReactModel";
import { APIToAddress } from "../../../../utilities/address/conversionUtils";
import { APIToPhone } from "../../../../utilities/phone/conversionUtils";

export function APIToClaimAgent(apiClaimAgent: CommonClaimsAgentReactModel): IClaimAgent {
    return {
        id: apiClaimAgent.Id,
        agentName: apiClaimAgent.AgentName,
        mailingAddress: APIToAddress(apiClaimAgent.MailingAddress),
        shippingAddress: APIToAddress(apiClaimAgent.ShippingAddress),
        phone: APIToPhone(apiClaimAgent.Phone),
        website: apiClaimAgent.Website,
    };
}