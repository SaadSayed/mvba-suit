import { Alert } from "../../../TypeScript/Alert";
import { AlertType } from "../../interfaces/AlertType";
import { DeleteAPI } from "../../stores/abstractStores/interfaces";
import { alertToast } from "./alertToast";

export function deleteAPICheck(data: DeleteAPI): void {
    const id = data.ids[0] as string;
        if (!id) {
            alertToast({
                Type: AlertType.Danger,
                Text: 'Deletion failed. No ID provided',
            } as Alert)
            throw new Error('No ID provided');
        }
}