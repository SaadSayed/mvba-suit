/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { AddBatchModel } from "./AddBatchModel";
import { BatchListItemModel } from "./BatchListItemModel";
import { RadioButtonListModel } from "./RadioButtonListModel";
import { Alert } from "./Alert";

export interface BatchListModel {
    AddBatch: AddBatchModel;
    Items: BatchListItemModel[];
    DefaultBatch: RadioButtonListModel;
    TotalCount: number;
    Id: string;
    Batches: RadioButtonListModel;
    DefaultBatchId: string;
    Alert: Alert;
}
