import * as yup from 'yup';

export const SETUP_FORM_NAMES = {
    JURISDICTION: 'JurisdictionDefault',
    LETTER: 'JurisdictionLetterDefault'
}

export const setupFormValidation = yup.object({
    JurisdictionDefault: yup.string().typeError('Jurisdiction is required.').required('Jurisdiction is required.'),
    JurisdictionLetterDefault: yup.string().typeError('Letter is required.').required('Letter is required.')
}).required();
