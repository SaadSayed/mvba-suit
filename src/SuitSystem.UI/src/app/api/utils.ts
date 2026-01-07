import { Alert } from "../../TypeScript/Alert";
import { ReactResponseListModel } from "../../TypeScript/ClerksController.List.response";
import { ReactResponseModel } from "../../TypeScript/ReactResponseModel";
import { AlertType } from "../interfaces/AlertType";
import { isNotUndefinedOrNull } from "../utilities/utils";
import { alertToast } from "./configuration/alertToast";

const USER_WARNING_MESSAQGE = 'The server did not return a success message.';
const USER_ERROR_MESSAGE = 'The server did not return a valid response.';

export function checkResponseModel<T>(response: ReactResponseModel<T>) {
    const responseAlert: Alert = response?.Alert; 
    if (responseAlert?.Type !== AlertType.Success) {
        console.warn(`${USER_WARNING_MESSAQGE} Alert: ${responseAlert}`);
    }

    if (!isNotUndefinedOrNull(response?.Item)) {
        const alert = {
            Type: AlertType.Danger,
            Text: USER_ERROR_MESSAGE
        
        } as Alert;
        alertToast(alert)
        console.error(`${USER_ERROR_MESSAGE} Item: ${response.Item}`);
    }
}

export function checkResponseListModel<T>(response: ReactResponseListModel<T>) {
    const responseAlert: Alert = response?.Alert; 
    if (responseAlert.Type !== AlertType.Success) {
        console.warn(`${USER_WARNING_MESSAQGE}. Alert: ${responseAlert}`);
    }

    if (!isNotUndefinedOrNull(response?.Items)) {
        const alert = {
            Type: AlertType.Danger,
            Text: USER_ERROR_MESSAGE
        
        } as Alert;
        alertToast(alert)
        console.error(`${USER_ERROR_MESSAGE} Items: ${response.Items}`);
    }
}