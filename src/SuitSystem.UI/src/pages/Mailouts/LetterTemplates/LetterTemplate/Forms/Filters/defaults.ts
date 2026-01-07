import { ACCOUNT_TAX_RECORDS_DEFAULTS } from "./AccountsAndTaxRecords/defaults";
import { CONSTRAINTS_DEFAULTS } from "./PropertyTypeYearSelection/defaults";
import { HOLDS_DEFAULTS } from "./Holds/defaults";
import { PROPERTY_TYPE_DEFAULTS } from "./PropertyTypes/defaults";
import { STATUS_DEFAULTS } from "./Status/defaults";
import { TAX_YEAR_DEFAULTS } from "./TaxYear/defaults";

export const FILTER_DEFAULTS = {
    ...TAX_YEAR_DEFAULTS,
    ...CONSTRAINTS_DEFAULTS,
    ...PROPERTY_TYPE_DEFAULTS,
    ...STATUS_DEFAULTS,
    ...ACCOUNT_TAX_RECORDS_DEFAULTS,
    ...HOLDS_DEFAULTS,
}