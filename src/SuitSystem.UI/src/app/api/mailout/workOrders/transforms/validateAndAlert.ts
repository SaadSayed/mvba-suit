import { Alert } from "../../../../../TypeScript/Alert";
import { WorkOrderModel } from "../../../../../TypeScript/WorkOrderModel";
import { AlertType } from "../../../../interfaces/AlertType";
import { camelCaseToWords } from "../../../../utilities/text/camelCaseToWords";
import { alertToast } from "../../../configuration/alertToast";

export function validateAndAlert<T extends {}>(api: T, objectDescription = "object", propertiesOkayForNull: string[] = []): void {
    for (const key in api) {
        if (api.hasOwnProperty(key) && api[key] === null && !propertiesOkayForNull.includes(key)) {
            const alert = {
                Type: AlertType.Warning,
                Text: `${objectDescription} is missing ${camelCaseToWords(key)}`
            } as Alert;
            alertToast(alert);
        }
      }
}