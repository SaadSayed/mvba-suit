import { IBankruptcyAdvancedSearchFormData } from '../../../../pages/Bankruptcy/AdvancedSearch/interfaces';

export const SORT_BY_LIST = [
    {
        value: 'datefiled',
        label: 'Date Filed'
    },
    {
        value: 'totalclaimed',
        label: 'Total Claimed'
    },
    {
        value: 'totaldue',
        label: 'Total Due'
    }
];

export const CLAIMANT_TYPE_LIST = [
    {
        value: 'claimant',
        label: 'Claimant'
    },
    {
        value: 'potentialclaimant',
        label: 'Potential Claimant'
    },
    {
        value: 'both',
        label: 'Both'
    }
];

export const ADVANCED_SEARCH_DEFAULT: IBankruptcyAdvancedSearchFormData = {
    ClaimantType: 'claimant',
    Claimants: [],
    ChapterTypes: [],
    Courts: [],
    BankruptcyStatusTypes: [],
    ActivityTypes: [],
    FilingDateFrom: null,
    FilingDateTo: null,
    StatusDateFrom: null,
    StatusDateTo: null,
    ActivityDateFrom: null,
    ActivityDateTo: null,
    AssetTypes: [],
    ExcludeCasesWithNoAccounts: false,
    SortBy: 'datefiled'
};
