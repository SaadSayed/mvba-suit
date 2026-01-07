import { ReactPhoneModel } from "../../../TypeScript/ReactPhoneModel";
import { IPhoneWithExtensionFormData } from "./interfaces";

export function phoneFormToAPIPhone<T extends IPhoneWithExtensionFormData>(phone: T): ReactPhoneModel {
    return {
        Number: phone.PhoneNumber,
        Extension: phone.PhoneExtension,
    };
}