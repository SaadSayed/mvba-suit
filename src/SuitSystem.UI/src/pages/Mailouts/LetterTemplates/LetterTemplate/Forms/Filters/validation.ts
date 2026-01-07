
import { accountsAndTaxRecordsValidation } from './AccountsAndTaxRecords/validation';
import { contraintsValidation } from './PropertyTypeYearSelection/validation';
import { holdsValidation } from './Holds/validation';
import { statusValidation } from './Status/validation';
import { taxYearValidation } from './TaxYear/validation';
import { propertyTypesValidation } from './PropertyTypes/validation';

export const filterValidation = {
    ...taxYearValidation,
    ...contraintsValidation,
    ...propertyTypesValidation,
    ...statusValidation,
    ...accountsAndTaxRecordsValidation,
    ...holdsValidation
};
