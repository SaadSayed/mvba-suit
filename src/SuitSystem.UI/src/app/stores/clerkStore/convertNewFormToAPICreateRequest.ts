import { faxFormToAPIFax } from "../../../components/Form/FaxWithExtension/faxFormToAPIFax";
import { phoneFormToAPIPhone } from "../../../components/Form/PhoneWithExtension/phoneFormToAPIPhone";
import { IClerkFormData } from "../../../pages/reference/Clerks/Edit/interfaces";
import { Request } from "../../../TypeScript/ClerksController.Create.request";
import { addressFormToAPIAddress, addressFormToAPIRequest } from "../../utilities/address/addressFormToAPIAddress";

export function convertNewFormToAPICreateRequest(form: IClerkFormData): Request {
    return {
        ClerkTypeKey: form.ClerkType,
        CountyKey: form.ClerkCounty,
        CourtesyTitleTypeKey: form.CourtesyTitle ?? '',
        Name: form.Name,
        Phone: phoneFormToAPIPhone<IClerkFormData>(form),
        Fax: faxFormToAPIFax<IClerkFormData>(form),
        ...addressFormToAPIRequest<IClerkFormData>(form)
    }
}