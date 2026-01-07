import makeAutoObservable from "mobx-store-inheritance";
import { IBankruptcyClaim } from "../../../../pages/Bankruptcy/Claimant/interfaces";
import { getClaims } from "../../../api/bankruptcy/claims/getClaims";

export default class BankruptcyClaimStore {
    claimRegistry = new Map<string, IBankruptcyClaim>();

    constructor() {
        makeAutoObservable(this);
    }

    claimList = async (ids: string[]): Promise<IBankruptcyClaim[]> => {
        // First figure out which ids are not in the registry
        const missingIds = ids.filter((id) => !this.claimRegistry.has(id));

        // If not found, fetch from the API
        if (missingIds.length > 0) {
            // Fetch the claims from the API
            const claims = await getClaims(missingIds);

            // Set the claims in the registry
            this.setClaimList(claims);
        }

        // Return the claims from the registry
        return this.getClaimList(ids);
    }
    private setClaimList = (claims: IBankruptcyClaim[]) => {
        claims.forEach((claim) => {
            this.claimRegistry.set(claim.id, claim);
        });
    }

    private getClaimList = (ids: string[]): IBankruptcyClaim[] => {
        return ids.map((id) => this.claimRegistry.get(id)).filter(Boolean) as IBankruptcyClaim[];
    }
}