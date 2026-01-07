import * as yup from 'yup';
import { validateInput } from '../../../../../components/Form/validateSchema';

export const setupFormValidation = yup.object({
    JurisdictionDefault: validateInput('Jurisdiction is required.'),
    JurisdictionLetterDefault: validateInput('Letter is required.')
})
