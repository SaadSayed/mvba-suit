
import { faxFormToAPIFax } from "../../../components/Form/FaxWithExtension/faxFormToAPIFax";
import { phoneFormToAPIPhone } from "../../../components/Form/PhoneWithExtension/phoneFormToAPIPhone";
import { IClerkFormData } from "../../../pages/reference/Clerks/Edit/interfaces";
import { Request } from "../../../TypeScript/ClerksController.Update.request";
import { addressFormToAPIAddress, addressFormToAPIRequest } from "../../utilities/address/addressFormToAPIAddress";

export function convertEditFormToAPIUpdateRequest(form: IClerkFormData, id: string): Request {
    return {
        Id: id,
        CourtesyTitleTypeKey: form.CourtesyTitle ?? '',
        Name: form.Name,
        Phone: phoneFormToAPIPhone<IClerkFormData>(form),
        Fax: faxFormToAPIFax<IClerkFormData>(form),
        ...addressFormToAPIRequest<IClerkFormData>(form)
    }
}