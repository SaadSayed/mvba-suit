
import { faxFormToAPIFax } from "../../../../../components/Form/FaxWithExtension/faxFormToAPIFax";
import { phoneFormToAPIPhone } from "../../../../../components/Form/PhoneWithExtension/phoneFormToAPIPhone";
import { ICommonBankruptcyAttorneyFormData } from "../../../../../pages/reference/CommonBankruptcyAttorneys/Edit/interfaces";
import { Request } from '../../../../../TypeScript/CommonBankruptcyAttorneysController.Create.request';
import { addressFormToAPIAddress, addressFormToAPIRequest } from "../../../../utilities/address/addressFormToAPIAddress";

export function formDataToAPICreate(data: ICommonBankruptcyAttorneyFormData): Request {
    return {
        Name: data.Name,
        FirmName: data.FirmName,
        Email: data.Email,
        Phone: phoneFormToAPIPhone<ICommonBankruptcyAttorneyFormData>(data),
        Fax: faxFormToAPIFax<ICommonBankruptcyAttorneyFormData>(data),
        ...addressFormToAPIRequest<ICommonBankruptcyAttorneyFormData>(data),
    }
}

