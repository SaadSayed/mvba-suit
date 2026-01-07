import { ICommonBankruptcyAttorneyFormData } from "../../../../../pages/reference/CommonBankruptcyAttorneys/Edit/interfaces";
import { Request } from '../../../../../TypeScript/CommonBankruptcyAttorneysController.Update.request';
import { formDataToAPICreate } from "./formDataToAPICreate";

export function formDataToAPIUpdate(data: ICommonBankruptcyAttorneyFormData, id: string): Request {
    return {
        Id: id,
        ...formDataToAPICreate(data),
    };
}