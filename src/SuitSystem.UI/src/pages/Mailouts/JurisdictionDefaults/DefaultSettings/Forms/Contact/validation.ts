import * as yup from 'yup';

export const contactValidation = {
    ContactName: yup.string().required('Contact Name is required'),
    ContactType: yup.string(),
    ContactPhone: yup.string(),
    ContactFax: yup.string(),
    Email: yup.string()
}