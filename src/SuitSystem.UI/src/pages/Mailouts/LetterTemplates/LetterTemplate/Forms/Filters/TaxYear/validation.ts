import * as yup from 'yup';
import {
    validateCheckbox,
    validateDate,
    validateInput,
    validateSelect,
    validateYear
} from '../../../../../../../components/Form/validateSchema';
const YEAR_ERROR_MESSAGE = 'Year must be exactly 4 digits.';

export const taxRecordValidation = {
    TaxYearFilterType: validateSelect('Tax record filter type is required.'),
    TaxYearBegin: yup.string().when('TaxYearFilterType', {
        is: (val: string) => val === 'between',
        then: (schema) =>
            schema
                .required('Begin year is required.')
                .matches(/^[0-9]+$/, 'Must be only digits.')
                .min(4, YEAR_ERROR_MESSAGE)
                .max(4, YEAR_ERROR_MESSAGE),
        otherwise: (schema) => schema
    }),
    TaxYearEnd: yup.string().when('TaxYearFilterType', {
        is: (val: string) => val === 'between',
        then: (schema) =>
            schema
                .required('End year is required.')
                .matches(/^[0-9]+$/, 'Must be only digits.')
                .min(4, YEAR_ERROR_MESSAGE)
                .max(4, YEAR_ERROR_MESSAGE),
        otherwise: (schema) => schema
    })
};

export const specificYearValidation = {
    SpecificYearSelection: yup.boolean(),
    CurrentYearRequirement: validateInput(),
    PriorYearRequirement: validateInput()
};

export const taxYearValidation = {
    ...taxRecordValidation,
    ...specificYearValidation,
    CannotHaveTaxesBefore: validateYear(),
    CannotHaveTaxesAfter: validateYear(),
    MostRecentTaxesAfter: validateYear(),
};

export const taxYearValidationSchema = yup.object(taxYearValidation);