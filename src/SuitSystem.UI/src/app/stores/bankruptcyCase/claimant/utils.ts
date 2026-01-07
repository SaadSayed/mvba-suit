import { IJurisdiction } from "../../../../pages/Jurisdiction/interfaces";
import { IPotentialClaimantJurisdiction } from "./interfaces";

export function jurisdictionToPotentialClaimantJurisdiction(
    jurisdiction: IJurisdiction,
    isSuggested: boolean
): IPotentialClaimantJurisdiction {
    return {
        ...jurisdiction,
        isSuggested,
    };
}