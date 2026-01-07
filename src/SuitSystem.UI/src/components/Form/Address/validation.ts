import { validateInput, validateSelect, validateZipCode, validateZipPlus } from "../validateSchema";
import { CITY_ERROR_MESSAGE, STATE_ERROR_MESSAGE, STREET_ERROR_MESSAGE, ZIP_CODE_ERROR_MESSAGE } from "./constants";
import { ADDRESS_FORM_NAMES, PHYSICAL_ADDRESS_FORM_NAMES } from "./interface";
import * as yup from 'yup';

export const addressValidation = {
    CareOf: validateInput(),
    Street: validateInput(),
    City: validateInput(),
    State: validateSelect(),
    ZipCode: validateZipCode,
    ZipPlus: validateZipPlus,
}

export const createAddressValidation = (name: string) => {
    return {
        [`${name}${ADDRESS_FORM_NAMES.CareOf}`]:validateInput(),
        [`${name}${ADDRESS_FORM_NAMES.Street}`]:validateInput(),
        [`${name}${ADDRESS_FORM_NAMES.City}`]:validateInput(),
        [`${name}${ADDRESS_FORM_NAMES.State}`]:validateInput(),
        [`${name}${ADDRESS_FORM_NAMES.ZipCode}`]: validateZipCode,
        [`${name}${ADDRESS_FORM_NAMES.ZipPlus}`]: validateZipPlus,
    }
}

export const addressValidationRequired = {
    [ADDRESS_FORM_NAMES.CareOf]: yup.string(),
    [ADDRESS_FORM_NAMES.Street]: yup.string().required(STREET_ERROR_MESSAGE),
    [ADDRESS_FORM_NAMES.City]: yup.string().required(CITY_ERROR_MESSAGE),
    [ADDRESS_FORM_NAMES.State]: yup.string().required(STATE_ERROR_MESSAGE),
    [ADDRESS_FORM_NAMES.ZipCode]: validateZipCode.required(ZIP_CODE_ERROR_MESSAGE),
    [ADDRESS_FORM_NAMES.ZipPlus]: validateZipPlus,
}

export const physicalAddressValidation = {
    [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalCareOf]: yup.string(),
    [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalStreet]: yup.string(),
    [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalCity]: yup.string(),
    [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalState]: yup.string(),
    [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalZipCode]: validateZipCode,
    [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalZipPlus]: validateZipPlus,
}

export const physicalAddressValidationRequired = {
    [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalCareOf]: yup.string(),
    [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalStreet]: yup.string().required(STREET_ERROR_MESSAGE),
    [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalCity]: yup.string().required(CITY_ERROR_MESSAGE),
    [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalState]: yup.string().required(STATE_ERROR_MESSAGE),
    [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalZipCode]: validateZipCode.required(ZIP_CODE_ERROR_MESSAGE),
    [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalZipPlus]: validateZipPlus,
}
