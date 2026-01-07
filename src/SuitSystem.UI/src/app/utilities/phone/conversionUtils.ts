import { formatPhoneNumber, getPhoneNumberURI } from "./formatPhoneNumber";
import { ReactPhoneModel } from "../../../TypeScript/ReactPhoneModel";
import { IPhone} from "../../interfaces/IPhone";

export function removeLeadingDigits(phoneNumber: string): string {
    const len  = phoneNumber.length;
    if (len < 10) return phoneNumber;
    return phoneNumber.substring(len - 10);
}
// (512) 555-4545 => 5125554545
export function removeNonDigits(phoneNumber: string): string {
    return phoneNumber.replace(/\D/g,'');
}

export function formatRawPhoneNumber(phoneNumber: string): string {
    return removeLeadingDigits(removeNonDigits(phoneNumber))
}

/* 
 *  ReactPhoneModel sometimes returns as undefined or null from the API.
 *  This function converts a ReactPhoneModel to an IPhone.  
 *  If the ReactPhoneModel is null | undefined or has a null object shape, returned IPhone will have string values.
 */
export function APIToPhone(phone?: ReactPhoneModel | null): IPhone {
    if (!phone?.Number) return { 
        number: "",
        extension: "",
        formattedNumber: "",
        uri: ""
    }
    return {
        number: formatRawPhoneNumber(phone.Number),
        extension: phone.Extension ?? "",
        formattedNumber: formatPhoneNumber(phone.Number, phone.Extension ?? ''),
        uri: getPhoneNumberURI(phone.Number, phone.Extension ?? ''),
    }
}

