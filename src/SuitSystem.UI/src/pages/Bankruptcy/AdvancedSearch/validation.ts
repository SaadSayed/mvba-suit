import * as yup from 'yup';
import { validateCheckbox, validateCheckGroup, validateDate, validateMultiSelect, validateRadio } from '../../../components/Form/validateSchema';

export const advancedSearchValidationSchema = yup.object({
    ClaimantType: validateRadio(),
    Claimants: validateMultiSelect(),
    ChapterTypes: validateMultiSelect(),
    Courts: validateMultiSelect(),
    BankruptcyStatusTypes: validateMultiSelect(),
    ActivityTypes: validateMultiSelect(),
    FilingDateFrom: validateDate(),
    FilingDateTo: validateDate(),
    StatusDateFrom: validateDate(),
    StatusDateTo: validateDate(),
    ActivityDateFrom: validateDate(),
    ActivityDateTo: validateDate(),
    AssetTypes: validateMultiSelect(),
    ExcludeCasesWithNoAccounts: validateCheckbox(),
    SortBy: validateRadio(),
})