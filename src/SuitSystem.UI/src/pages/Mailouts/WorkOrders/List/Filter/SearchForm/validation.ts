import * as yup from 'yup';
import {
    validateInput,
    validateListOption,
    validateListOptionArray,
    validateMultiSelect
} from '../../../../../../components/Form/validateSchema';

export const filterValidation = yup.object({
    Jurisdiction: validateListOptionArray,
    LetterTemplate: validateListOptionArray,
    Status: validateInput(),
    Month: validateListOptionArray,
    Year: validateListOptionArray
});
