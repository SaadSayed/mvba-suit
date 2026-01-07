import { Alert } from "../../../TypeScript/Alert";
import { HoldModel } from "../../../TypeScript/HoldModel";
import { alertToast } from "../../api/configuration/alertToast";
import { AlertType } from "../../interfaces/AlertType";
import { IHold } from "../../interfaces/IHold";

export function transformHoldModelToIHold(hold: HoldModel | null): IHold {
    if (!hold) {
        alertToast({
            Type: AlertType.Danger, 
            Text: 'Hold not found'
    } as Alert);
        return {
            id: '',
            name: '',
            description: '',
            holdCode: '',
            priority: 0,
            reportingOnly: false,
            isDataload: false,
        }
    }
    return {
        id: hold.Id,
        name: hold.Name,
        description: hold.Description ?? '',
        holdCode: hold.HoldCode ?? '',
        priority: hold.Priority ?? '',
        reportingOnly: hold.ReportingOnly ?? false,
        isDataload: hold.IsDataload ?? false,
    }
}