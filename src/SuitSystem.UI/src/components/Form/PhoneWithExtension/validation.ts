import { validatePhoneNumber, validatePhoneExtension } from "../validateSchema";
import { PHONE_NAMES, FAX_NAMES } from "./constants";


export const phoneValidation = {
    PhoneNumber: validatePhoneNumber(),
    PhoneExtension: validatePhoneExtension
}

export const faxValidation = {
    FaxNumber: validatePhoneNumber(),
    FaxExtension: validatePhoneExtension
}