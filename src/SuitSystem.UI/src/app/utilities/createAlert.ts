import { AlertType } from "../interfaces/AlertType"

export function createAlertType(alertType?: string): AlertType {
    if (alertType) {
        switch (alertType) {
            case "success":
                return AlertType.Success;
            case "danger":
                return AlertType.Danger;
            case "warning":
                return AlertType.Warning;
            default:
                return AlertType.Empty;
        }
    }
    return AlertType.Empty;
}