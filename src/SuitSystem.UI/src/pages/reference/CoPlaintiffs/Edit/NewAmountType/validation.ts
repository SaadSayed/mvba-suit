import * as yup from 'yup';
import { IAmountTypeFormData } from './interfaces';
import { validateInput } from '../../../../../components/Form/validateSchema';


export const validation = yup.object({
    Description: validateInput('Description is required.'),
    Fee: validateInput(),
    Inactive: yup.boolean().required(),
}).required();

export const defaultValues: IAmountTypeFormData = {
    Description: '',
    Fee: '',
    Inactive: false,
}