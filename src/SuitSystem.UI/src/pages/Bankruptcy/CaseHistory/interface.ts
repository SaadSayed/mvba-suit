import * as yup from 'yup';
import { bankruptcyCaseHistoryValidation } from "./Edit/validation";
import { IListOption } from '../../../app/interfaces/IListOption';


/**
 * There is a known typo in the API for this event type.
 * It is spelled "reactiavted" instead of "reactivated".
 * This is a temporary fix to handle the typo until it can be corrected in the API.
 * @see  https://github.com/mvbalaw/mvba-suit/issues/922
 */
export enum BankruptcyCaseEventType {
    CaseRemoved = "caseremoved",
    ChapterChanged = "chapterchanged",
    ClaimantEvent = "clientactivity",
    Comment = "comment",
    DocumentCreated = "documentcreated",
    FileDelete = "filedelete",
    FileEdit = "fileedit",
    FileUpload = "fileupload",
    PropertyAdded = "propertyadded",
    PropertyDeactivated = "propertydeactivated", // <-- Typo: https://github.com/mvbalaw/mvba-suit/issues/922
    PropertyReactivated = "propertyreactiavted",
    PropertyRemoved = "propertyremoved",
    StatusChanged = "statuschanged",
    SuitFlagRemoved = "suitflagremoved",
    SuitFlagged = "suitflagged",
    SuitsSearched = "suitssearched",
    TractAdded = "tractadded",
    TractDeactivated = "tractdeactivated", // // <-- Typo: https://github.com/mvbalaw/mvba-suit/issues/922
    TractReactivated = "tractreactiavted",
    TractRemoved = "tractremoved"
}

export enum BankruptcyCaseEventFilterType {
    CaseStatus = 'casestatus',
    Claimants = 'claimants',
    Comments = 'comments',
    Documents = 'documents',
    Files = 'files',
    AccountsTracts = 'accountstracts',
    LinkedSuits = 'linkedsuits',
}

export interface IEventUrl {
    itemType:'suit' | '';
    itemId: string;
    route: string;
}

export interface IBankruptcyCaseHistory {
    id: string;
    eventDescription: string;
    eventUrl: IEventUrl; 
    createDate: Date | string;
    eventDate: Date | string;
    eventCategory: IListOption<BankruptcyCaseEventType>;
    user: IListOption;
}

export type IBankruptcyCaseHistoryFormData = yup.Asserts<typeof bankruptcyCaseHistoryValidation>
export type IBankruptcyCaseHistoryFormNames = keyof IBankruptcyCaseHistoryFormData;