import { ReactPhoneModel } from "../../../TypeScript/ReactPhoneModel";
import { IFaxWithExtensionFormData } from "../PhoneWithExtension/interfaces";


export function faxFormToAPIFax<T extends IFaxWithExtensionFormData>(phone: T): ReactPhoneModel {
    return {
        Number: phone.FaxNumber,
        Extension: phone.FaxExtension,
    };
}