
import { INTERNATIONAL_ADDRESS_FORM_NAMES } from "./constants";

import { validateListOption, validateZipCode, validateZipPlus , validatePostalCode} from "../validateSchema";

import * as yup from 'yup';

export const internationalAddressValidation = {
    [INTERNATIONAL_ADDRESS_FORM_NAMES.Country]: validateListOption,
    [INTERNATIONAL_ADDRESS_FORM_NAMES.CareOf]: yup.string(),
    [INTERNATIONAL_ADDRESS_FORM_NAMES.Street]: yup.string(),
    [INTERNATIONAL_ADDRESS_FORM_NAMES.City]: yup.string(),
    [INTERNATIONAL_ADDRESS_FORM_NAMES.State]: validateListOption,
    [INTERNATIONAL_ADDRESS_FORM_NAMES.PostalCode]: validatePostalCode,
    [INTERNATIONAL_ADDRESS_FORM_NAMES.ZipCode]: validateZipCode,
    [INTERNATIONAL_ADDRESS_FORM_NAMES.ZipPlus]: validateZipPlus,
}