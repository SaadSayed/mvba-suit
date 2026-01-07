import * as yup from 'yup';
import { filterValidation } from './Forms/Filters/validation';
import { letterValidation } from './Forms/LetterDetails/letterValidation';
import { validateCheckbox } from '../../../../components/Form/validateSchema';
import { taxYearValidation } from './Forms/Filters/TaxYear/validation';
import { contraintsValidation } from './Forms/Filters/PropertyTypeYearSelection/validation';
import { propertyTypesValidation } from './Forms/Filters/PropertyTypes/validation';
import { statusValidation } from './Forms/Filters/Status/validation';
import { accountsAndTaxRecordsValidation } from './Forms/Filters/AccountsAndTaxRecords/validation';
import { holdsValidation } from './Forms/Filters/Holds/validation';

export const validation = yup.object({
    ...letterValidation,
    ...taxYearValidation,
    ...contraintsValidation,
    ...propertyTypesValidation,
    ...statusValidation,
    ...accountsAndTaxRecordsValidation,
    ...holdsValidation,
    ...{ IncludeSpanish: validateCheckbox() },
});
