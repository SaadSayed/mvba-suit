import { PROPERTY_TYPE_FORM_NAMES } from "./interfaces";
import { validateListOption } from "../validateSchema";

export const propertyTypeValidation = {
    [PROPERTY_TYPE_FORM_NAMES.PropertyType]: validateListOption,
}