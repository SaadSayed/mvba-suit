import { ReactPhoneModel } from "../../TypeScript/ReactPhoneModel";
import { formatPhoneNumber, getPhoneNumberURI } from "../utilities/phone/formatPhoneNumber"

export interface IPhone {
    number: string;
    extension: string;
    formattedNumber: string;
    uri: string;
}
