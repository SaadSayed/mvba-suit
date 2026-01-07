import * as yup from 'yup'
import { validateInput } from '../../../../components/Form/validateSchema'

export const bankruptcyCaseHistoryValidation = yup.object({
    Comment: validateInput('Comment is required'),
    CreateDate: validateInput(),
    EventDate: validateInput(),
    User: validateInput()
});