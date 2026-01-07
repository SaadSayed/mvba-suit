/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { AddWorkingSetModel } from "./AddWorkingSetModel";
import { AddReactWorkingSetModel } from "./AddReactWorkingSetModel";
import { WorkingSetListItemModel } from "./WorkingSetListItemModel";
import { ShareWorkingSetsWithUserModel } from "./ShareWorkingSetsWithUserModel";
import { RadioButtonListModel } from "./RadioButtonListModel";
import { Alert } from "./Alert";

export interface WorkingSetListModel {
    AddWorkingSet: AddWorkingSetModel;
    AddReactWorkingSet: AddReactWorkingSetModel;
    Items: WorkingSetListItemModel[];
    ShareWorkingSetsWithUser: ShareWorkingSetsWithUserModel;
    TotalCount: number;
    DefaultWorkingSet: RadioButtonListModel;
    WorkingSets: RadioButtonListModel;
    DefaultWorkingSetId: number;
    Alert: Alert;
}
