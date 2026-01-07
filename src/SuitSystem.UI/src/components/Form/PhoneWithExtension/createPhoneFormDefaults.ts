import { IPhone } from "../../../app/interfaces/IPhone";
import { IPhoneWithExtensionFormData } from "./interfaces";

export function createPhoneFormDefaults(phone: IPhone | undefined): IPhoneWithExtensionFormData {
    return {
        PhoneNumber: phone?.number ?? '',
        PhoneExtension: phone?.extension ?? '',
    };
}