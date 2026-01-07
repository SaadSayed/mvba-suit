import * as yup from 'yup';
import {
    validateCheckbox,
    validateInput,
    validateNumber,
    validateYear
} from '../../../../../../components/Form/validateSchema';

export const letterValidation = {
    Name: validateInput('Name is required.'),
    Description: validateInput(),
    LetterCode: validateInput('Letter Code is required.'),
    MaxAccounts: validateNumber(),
    TaxCodeYear: validateYear(),
    TaxCodeDate: yup.date().nullable(),
    DeadlineDate: yup.date().nullable(),
    CalculateDeadlineDate: validateCheckbox(),
    IncludeSpanish: validateCheckbox()  
};

export const letterValidationSchema = yup.object(letterValidation);
