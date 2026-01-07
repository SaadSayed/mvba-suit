import {
    OptionAccountsOrTaxRecords,
    OptionIncludeExcludeOnly,
    OptionMustMustNotMay,
    OptionNoneRequireExclude
} from '../interfaces/options';

const ERROR_MSG = 'The API returned an unexpected value';

export function APIToOptionNoneRequiredExclude(
    api: string | null
): OptionNoneRequireExclude {
    switch (api) {
        case 'none':
            return OptionNoneRequireExclude.None;
        case 'require':
            return OptionNoneRequireExclude.Require;
        case 'exclude':
            return OptionNoneRequireExclude.Exclude;
        default: {
            console.error(`APIToOptionNoneRequiredExclude ${ERROR_MSG} '${api}'`);
            return OptionNoneRequireExclude.None;
        }
    }
}

export function APIToOptionAccountsAndTaxRecords(
    api: string | null
): OptionAccountsOrTaxRecords | null {
    switch (api) {
        case 'taxrecords':
            return OptionAccountsOrTaxRecords.TaxRecords;
        case 'accounts':
            return OptionAccountsOrTaxRecords.Accounts;
        default: {
            console.error(`APIToOptionAccountsAndTaxRecords ${ERROR_MSG} '${api}'`);
            return null;
        }
    }
}

export function APIToOptionIncludeExcludeOnly(
    api: string | null
): OptionIncludeExcludeOnly | null {
    switch (api) {
        case 'include':
            return OptionIncludeExcludeOnly.Include;
        case 'exclude':
            return OptionIncludeExcludeOnly.Exclude;
        case 'only':
            return OptionIncludeExcludeOnly.Only;
        default: {
            console.error(`APIToOptionIncludeExcludeOnly ${ERROR_MSG} '${api}'`);
            return null;
        }
    }
}

export function APIToOptionMustMustNotMay(
    api: string | null
): OptionMustMustNotMay | null {
    switch (api) {
        case 'must':
            return OptionMustMustNotMay.Must;
        case 'mustnot':
            return OptionMustMustNotMay.MustNot;
        case 'may':
            return OptionMustMustNotMay.May;
        default: {
            console.error(`APIToOptionMustMustNotMay ${ERROR_MSG} '${api}'`);
           return null;
        }
    }
}
