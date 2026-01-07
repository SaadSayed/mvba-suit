import { IJurisdiction } from "../../../../pages/Jurisdiction/interfaces";

export interface IPotentialClaimantJurisdiction extends IJurisdiction {
    isSuggested: boolean;
}