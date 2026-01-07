import { createCase } from "./createCase";
import { generateDocumentSetup } from "./generateDocumentSetup";
import { getCase } from "./getCase";
import { getClaimantTractsList } from "./getClaimantTractsList";
import { showTaxes } from "./showTaxes";
import { pacerSummaryToCase } from "./pacerSummaryToCase";
import { sendLastAction } from "./sendLastAction";
import { updateCase } from "./updateCase";
import { updateTaxes } from "./updateTaxes";

export default {
    getCase,
    updateCase,
    createCase,
    generateDocumentSetup,
    getClaimantTractsList,
    sendLastAction,
    pacerSummaryToCase,
    showTaxes,
    updateTaxes
}