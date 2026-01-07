/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { DropDownListModel } from "./DropDownListModel";
import { Alert } from "./Alert";
import { ValidationModel } from "./ValidationModel";

export interface ShareWorkingSetsWithUserModel {
    WorkingSetIds: number[];
    User: DropDownListModel;
    Comment: string;
    Alert: Alert;
    Validation: ValidationModel;
    ClassName: string;
}
