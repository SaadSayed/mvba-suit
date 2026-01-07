import * as yup from 'yup';
import {
    validateInput,
    validateSelect,
    validateYear
} from '../../../../../components/Form/validateSchema';
import { ITaxRecordFormData } from '../../interfaces';

function hasNonEmptyBaseTax(arr: ITaxRecordFormData[]): boolean {
    return arr.some(
        (item) => typeof item.BaseTax === 'string' && item.BaseTax.trim() !== ''
    );
}

export const validationSchema = yup.object().shape({
    AccountNumber: validateInput('Account Number is required'),
    GeoNumber: validateInput(),
    PropertyType: validateSelect(),
    Jurisdiction: validateSelect('Jurisdiction is required'),
    TaxRecords: yup.array().nullable(),
    NewTaxRecords: yup.array().nullable(),
    NewTaxYear: yup.string().when('NewTaxRecords', (NewTaxRecords) => {
        return NewTaxRecords &&
            NewTaxRecords.length > 0 &&
            hasNonEmptyBaseTax(NewTaxRecords[0])
            ? validateYear('New Tax Year is required')
            : yup.string();
    })
});
