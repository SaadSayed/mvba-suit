import { ReactPhoneModel } from "../../../TypeScript/ReactPhoneModel";
import { IPhone } from "../../interfaces/IPhone";
import { formatRawPhoneNumber } from "./conversionUtils";

export function transformPhoneToAPIPhone(
    phoneNumber?: string,
    extension?: string
): ReactPhoneModel {
 
    return {
        Number: phoneNumber ? formatRawPhoneNumber(phoneNumber) : '',
        Extension: extension ?? ""
    }
}

export function phoneToAPIPhone(phone: IPhone): ReactPhoneModel {
    return {
        Number: formatRawPhoneNumber(phone.number),
        Extension: phone.extension
    }
}