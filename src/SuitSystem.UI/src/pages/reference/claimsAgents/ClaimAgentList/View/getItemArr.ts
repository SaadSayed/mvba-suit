import { IClaimAgent } from "../../interfaces";

export function getItemArr(claimAgent: IClaimAgent): string[] {
    return [
        claimAgent.agentName,
        claimAgent.mailingAddress.singleLineAddress,
        claimAgent.shippingAddress.singleLineAddress,
        claimAgent.phone.formattedNumber,
        claimAgent.website,
    ];
}