/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { SemanticDropDownListModel } from "./SemanticDropDownListModel";
import { DropDownListModel } from "./DropDownListModel";
import { Alert } from "./Alert";
import { ValidationModel } from "./ValidationModel";

export interface AddReactWorkingSetModel {
    Name: string;
    WorkingSetType: SemanticDropDownListModel;
    SelectedWorkingSetType: string;
    SettingType: SemanticDropDownListModel;
    SelectedSettingType: string;
    SaleDate: Date | null;
    SettingDate: Date | null;
    SettingTime: string;
    County: DropDownListModel;
    SelectedCounty: string;
    CourtType: SemanticDropDownListModel;
    CourtNumber: DropDownListModel;
    SettingLocation: SemanticDropDownListModel;
    SelectedCourtType: string;
    SelectedCourtNumber: string;
    SelectedSettingLocation: string;
    OtherLocation: string;
    Alert: Alert;
    Validation: ValidationModel;
    ClassName: string;
}
