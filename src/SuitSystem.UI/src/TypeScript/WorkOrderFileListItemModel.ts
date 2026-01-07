/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";

export interface WorkOrderFileListItemModel {
    FileId: string;
    FileName: string;
    IsPublic: boolean;
    FileDescription: string;
    CreatedBy: KeyAndDescriptionReactModel;
    UpdatedBy: KeyAndDescriptionReactModel | null;
    CreateDate: string;
    UpdateDate: string | null;
    WorkOrderNumber: string;
}
