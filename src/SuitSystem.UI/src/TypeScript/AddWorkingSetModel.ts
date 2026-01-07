/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { SemanticDropDownListModel } from "./SemanticDropDownListModel";
import { DropDownListModel } from "./DropDownListModel";
import { Alert } from "./Alert";
import { ValidationModel } from "./ValidationModel";

export interface AddWorkingSetModel {
    Name: string;
    WorkingSetType: SemanticDropDownListModel;
    SettingType: SemanticDropDownListModel;
    SaleDate: Date | null;
    SettingDate: Date | null;
    SettingTime: string;
    County: DropDownListModel;
    CourtType: SemanticDropDownListModel;
    CourtNumber: DropDownListModel;
    SettingLocation: SemanticDropDownListModel;
    OtherLocation: string;
    Alert: Alert;
    Validation: ValidationModel;
    ClassName: string;
}
