import { ReactPhoneModel } from "../../../TypeScript/ReactPhoneModel";
import { IPhone } from "../../interfaces/IPhone";
import { APIToPhone } from "./conversionUtils";

export function transformFormDataToIPhone(
    phoneNumber: string,
    extension?: string
): IPhone {
    const phoneModel: ReactPhoneModel = {
        Number: phoneNumber,
        Extension: extension ?? ""
    }
    return APIToPhone(phoneModel);
}