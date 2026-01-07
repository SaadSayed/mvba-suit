/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { UrlInfo } from "./UrlInfo";
import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";

export interface BankruptcyHistoryEventReactModel {
    Id: string;
    EventDescription: string;
    EventUrl: UrlInfo;
    User: KeyAndDescriptionReactModel;
    CreateDate: string;
    EventDate: string;
    Comment: string;
    EventCategory: KeyAndDescriptionReactModel;
    BankruptcyCaseId: string;
}
