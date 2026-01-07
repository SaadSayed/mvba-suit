import * as yup from 'yup';
import { validateMultiSelect } from '../../../../components/Form/validateSchema';

export const claimantValidationSchema = yup.object({
    Claimants: validateMultiSelect("Please select at least one claimant."),
});