import * as yup from 'yup';
import { GENERATE_FORM_NAMES } from './constants';

export const validationSchema = yup.object({
    Dataload: yup.string().typeError('Dataload is required').required('Dataload is required'),
    BatchId: yup.string().nullable(),
    RunType: yup.string().typeError('Run type is required').required('Run type is required'),
    TaxType: yup.string().nullable().required(),
    TaxMin: yup.string(),
    TaxMax: yup.string(),
    AggregateTaxDueByOwner: yup.boolean(),
    FileFormat: yup.string().nullable().required(),
}).required();