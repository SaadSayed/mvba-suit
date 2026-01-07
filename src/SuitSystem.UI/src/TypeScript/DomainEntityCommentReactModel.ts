/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";

export interface DomainEntityCommentReactModel {
    Id: string;
    DomainId: string;
    ClientContext: KeyAndDescriptionReactModel[];
    Text: string;
    CreatedBy: KeyAndDescriptionReactModel;
    CreatedDate: string;
    DeletedBy: KeyAndDescriptionReactModel | null;
    DeletedDate: string | null;
    Status: string;
    Type: string;
    Version: string;
    UpdatedBy: KeyAndDescriptionReactModel | null;
    UpdatedDate: string | null;
    UpdateId: string | null;
}
