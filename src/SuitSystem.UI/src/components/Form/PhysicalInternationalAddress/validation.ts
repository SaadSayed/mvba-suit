import * as yup from 'yup';
import { PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES } from "./constants";
import { validateListOption, validatePostalCode, validateZipCode, validateZipPlus } from '../validateSchema';

export const physicalInternationalAddressValidation = {
    [PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES.PhysicalCountry]: validateListOption,
    [PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES.PhysicalCareOf]: yup.string(),
    [PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES.PhysicalStreet]: yup.string(),
    [PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES.PhysicalCity]: yup.string(),
    [PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES.PhysicalCounty]: yup.string(),
    [PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES.PhysicalState]: validateListOption,
    [PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES.PhysicalPostalCode]: validatePostalCode,
    [PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES.PhysicalZipCode]: validateZipCode,
    [PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES.PhysicalZipPlus]: validateZipPlus,
}