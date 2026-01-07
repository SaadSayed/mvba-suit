import { ICommonBankruptcyTrusteeFormData } from "../../../../../pages/reference/CommonBankruptcyTrustees/Edit/interfaces";
import { Request } from '../../../../../TypeScript/CommonBankruptcyTrusteesController.Update.request';
import { formDataToAPICreate } from "./formDataToAPICreate";

export function formDataToAPIUpdate(data: ICommonBankruptcyTrusteeFormData, id: string): Request {
    return {
        Id: id,
        ...formDataToAPICreate(data),
    };
}