import { validateCheckbox, validateMultiSelect, validateRadio } from "../../../../components/Form/validateSchema";
import * as yup from "yup";

export const documentSelectionValidation = yup.object({
    DocumentTypes: validateMultiSelect("You must select at least one document type"),
})

//TODO:  https://github.com/mvbalaw/mvba-suit/issues/920
export const documentSingleSelectionValidation = yup.object({
    DocumentTypes: validateRadio("You must select at least one document type"),
})

