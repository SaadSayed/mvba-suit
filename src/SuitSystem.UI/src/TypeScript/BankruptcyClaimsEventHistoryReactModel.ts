/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";

export interface BankruptcyClaimsEventHistoryReactModel {
    Id: string;
    CreateDate: string;
    EventDate: string;
    EventDescription: string;
    CanEditEvent: boolean;
    User: KeyAndDescriptionReactModel;
    Document: KeyAndDescriptionReactModel;
    ReferenceId: string;
}
