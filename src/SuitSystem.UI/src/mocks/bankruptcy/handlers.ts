import debtorOtherBusinessNamesHandlers from './debtorOtherBusinessNames/handlers';
import tractHandlers from './tracts/handlers';
import attorneyHandlers from './attorney/handlers';
import participantHandlers from './participants/handlers';
import historyHandlers from './history/handlers';
import caseHandlers from './case/handlers';
import claimantHandlers from './claimant/handlers';
import propertyAccountHandlers from './propertyAccounts/handler';
import linkedSuitsHandlers from "./linkedSuits/handlers";

export const bankruptcyHandlers = [
    ...debtorOtherBusinessNamesHandlers,
    ...tractHandlers,
    ...attorneyHandlers,
    ...participantHandlers,
    ...historyHandlers,
    ...caseHandlers,
    ...claimantHandlers,
    ...propertyAccountHandlers,
    ...linkedSuitsHandlers,
];