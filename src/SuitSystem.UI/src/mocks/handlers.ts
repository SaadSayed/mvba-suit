import { getSuitTypes } from './suits/handlers/getSuitTypes';
import searchHandlers from './search/handlers';
import coPlaintiffHandlers from './referencePages/coPlaintiffs/handlers';
import clerkHandlers from './referencePages/clerks/handlers';
import commonBankruptcyAttorneyHandlers from './referencePages/commonBankruptcyAttorneys/handlers'
import pacerNameHandlers from './referencePages/pacerNames/handlers';
import claimAgentHandlers from './referencePages/claimsAgents/handlers';
import commmonTrusteeHandlers from './referencePages/commonBankruptcyTrustees/handlers';
import bankruptcyCourtHandlers from './referencePages/bankruptcyCourts/handlers';
import newspaperHandlers from './referencePages/newspapers/handlers';
import holdsHandlers from './holds/handlers';
import addressHandlers from './address/handlers';
import mailoutHandlers from './mailouts/handlers';
import listHandlers from './list/handlers';
import systemHandlers from "./system/handlers";
import userHandlers from './user/handlers';
import { getCoPlaintiffTypeList } from './referencePages/coPlaintiffTypes/handlers/getCoPlaintiffTypeList';
import { bankruptcyHandlers } from './bankruptcy/handlers';
import commentHandlers from './comments/handlers';
export const handlers = [
    getCoPlaintiffTypeList,

    // suits
    getSuitTypes,
].concat(
    bankruptcyHandlers,
    bankruptcyCourtHandlers,
    clerkHandlers,
    commonBankruptcyAttorneyHandlers,
    commmonTrusteeHandlers,
    claimAgentHandlers,
    newspaperHandlers,
    coPlaintiffHandlers,
    holdsHandlers,
    addressHandlers,
    mailoutHandlers,
    listHandlers,
    pacerNameHandlers,
    systemHandlers,
    userHandlers,
    commentHandlers,
    searchHandlers
);
