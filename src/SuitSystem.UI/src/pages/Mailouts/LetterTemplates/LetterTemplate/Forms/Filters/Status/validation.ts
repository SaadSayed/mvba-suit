import * as yup from 'yup';
import { validateCheckGroup, validateRadio } from '../../../../../../../components/Form/validateSchema';

export const statusValidation = {
    IncludeBankruptcyAccounts: validateCheckGroup,
    ActiveSuits: validateRadio("Active Suits is required"),
    Judgments: validateRadio("Judgments is required"),
};

export const statusValidationSchema = yup.object(statusValidation);