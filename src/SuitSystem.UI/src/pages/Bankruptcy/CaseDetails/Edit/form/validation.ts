import * as yup from 'yup';
import { validateDate, validateInput, validateSelect } from '../../../../../components/Form/validateSchema';

export const validationSchema = yup.object({
    CaseNumber: validateInput('Case Number is required'),
    CourtState: validateSelect(),
    CourtDistrict: validateSelect(),
    CourtDivision: validateSelect(),
    DateFiled: yup.date().nullable(),//  validateDate(),
    Chapter: validateSelect(),
    Judge: validateInput(),
    SigningAttorney: validateSelect(),
    AssetIndicator: validateSelect(),
    ConversionDate: yup.date().nullable(), // validateDate(),
    Status: validateSelect(),
    StatusDate: yup.date().nullable(), //validateDate(),
    CaseAlert: validateInput(),
});
