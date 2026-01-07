import * as yup from 'yup';
import { validateDate, validateInput, validateSelect } from '../../../../components/Form/validateSchema';

export const createCaseValidationSchema = yup.object({
    CaseNumber: validateInput('Case Number is required'),
    CourtState: validateSelect(),
    CourtDistrict: validateSelect(),
    CourtDivision: validateSelect(),
    DateFiled: validateDate('Date Filed is required'),
    Chapter: validateSelect('Chapter type is required'),
    Judge: validateInput(),
    PacerSummary: validateInput(),
});
