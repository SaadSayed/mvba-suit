import * as yup from 'yup';
import {
    validateDate,
    validateSelect,
    validateYear
} from '../../../../components/Form/validateSchema';

export const generateSampleLettersValidation = yup.object({
    CalculationMonth: validateSelect(),
    CalculationYear: validateYear('Calculation Year is required'),
    NumberOfMonths: validateSelect('Number of Months is required'),
    LetterDate: validateDate('Letter Date is required'),
    CutoffDate: validateDate('Cutoff Date is required'),
    DeadlineDate: validateDate('Deadline Date is required'),
    TaxCodeDate: validateDate(),
    TaxCodeYear: validateYear()
});
