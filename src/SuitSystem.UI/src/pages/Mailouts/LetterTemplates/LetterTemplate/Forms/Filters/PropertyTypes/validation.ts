import * as yup from "yup";
import { validateMultiSelect } from "../../../../../../../components/Form/validateSchema";

export const propertyTypesValidation = {
    PropertyTypes: validateMultiSelect()
}

export const propertyTypesValidationSchema = yup.object(propertyTypesValidation);