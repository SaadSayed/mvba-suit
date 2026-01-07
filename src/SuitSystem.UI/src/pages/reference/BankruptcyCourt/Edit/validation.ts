import * as yup from 'yup'
import { validateInput } from '../../../../components/Form/validateSchema'

export const bankruptcyCourtValidation = yup.object({
    City: validateInput('City is requred'),
    District: validateInput(),
    State: validateInput("State is required"),
    Division: validateInput()
})

