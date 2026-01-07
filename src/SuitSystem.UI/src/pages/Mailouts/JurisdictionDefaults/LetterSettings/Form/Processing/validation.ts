import { validateCurrency, validateSelect } from "../../../../../../components/Form/validateSchema";
import * as yup from 'yup';

export const processingValidation = {   
    NumberOfMonths: validateSelect('Number of Months is required.'),
    MinimumAmount: validateCurrency('Minimum Amount is required.'),
}
