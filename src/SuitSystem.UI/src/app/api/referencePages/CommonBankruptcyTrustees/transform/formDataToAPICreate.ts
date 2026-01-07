import { faxFormToAPIFax } from "../../../../../components/Form/FaxWithExtension/faxFormToAPIFax";
import { phoneFormToAPIPhone } from "../../../../../components/Form/PhoneWithExtension/phoneFormToAPIPhone";
import { ICommonBankruptcyTrusteeFormData } from "../../../../../pages/reference/CommonBankruptcyTrustees/Edit/interfaces";
import { Request } from '../../../../../TypeScript/CommonBankruptcyTrusteesController.Create.request';
import { addressFormToAPIAddress, addressFormToAPIRequest } from "../../../../utilities/address/addressFormToAPIAddress";

export function formDataToAPICreate(data: ICommonBankruptcyTrusteeFormData): Request {
    return {
        Name: data.Name,
        Email: data.Email,
        Phone: phoneFormToAPIPhone<ICommonBankruptcyTrusteeFormData>(data),
        Fax: faxFormToAPIFax<ICommonBankruptcyTrusteeFormData>(data),
        ...addressFormToAPIRequest<ICommonBankruptcyTrusteeFormData>(data),
    }
}

