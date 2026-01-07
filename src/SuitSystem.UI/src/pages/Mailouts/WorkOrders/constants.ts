import {
    OptionAccountsOrTaxRecords,
    OptionIncludeExcludeOnly
} from '../../../app/interfaces/options';
import { TaxYearType } from '../LetterTemplates/LetterTemplate/Forms/Filters/TaxYear/interface';

export const RUN_TYPES = [
    {
        Value: 'First Run',
        Key: 'First Run'
    },
    {
        Value: 'Re Run',
        Key: 'Re Run'
    },
    {
        Value: 'Add On',
        Key: 'Add On'
    },
    {
        Value: 'Test',
        Key: 'Test'
    }
];

export const createTaxYearList = (year?: string) => {
    const lastYear = year ? year :  new Date().getFullYear() - 1;
    return [
        {
            label: 'between years inclusive',
            value: TaxYearType.Between
        },
        {
            label: `for ${lastYear}`,
            value: TaxYearType.For
        },
        {
            label: 'include all tax records',
            value: TaxYearType.All
        },
        {
            label: `prior to ${lastYear}`,
            value: TaxYearType.Prior
        },
        {
            label: 'prior to and including current year',
            value: TaxYearType.PriorAndIncluding
        }
    ];
};

// Is this static data?
export const PROPERTY_TYPES = [
    { label: 'Personal', value: 'personal' },
    { label: 'Oil', value: 'oil' },
    { label: 'Mobile Home', value: 'mobilehome' },
    { label: 'Other', value: 'other' },
    { label: 'Unknown', value: 'unknown' }
];

export const INCLUDE_EXCLUDE_ONLY = [
    { label: 'Include', value: OptionIncludeExcludeOnly.Include },
    { label: 'Exclude', value: OptionIncludeExcludeOnly.Exclude },
    { label: 'Only', value: OptionIncludeExcludeOnly.Only }
];

export const ACCOUNT_OR_RECORD = [
    { label: 'Tax Records', value: OptionAccountsOrTaxRecords.TaxRecords },
    { label: 'Accounts', value: OptionAccountsOrTaxRecords.Accounts }
];

export const MUST_MUST_NOT_MAY = [
    { label: 'Must', value: 'must' },
    { label: 'Must Not', value: 'mustNot' },
    { label: 'May', value: 'may' }
];
