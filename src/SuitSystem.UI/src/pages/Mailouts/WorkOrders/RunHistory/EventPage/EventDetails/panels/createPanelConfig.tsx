import { IWorkOrderEvent } from '../../../interface';
import AccountsAndTaxRecords from './AccountsAndTaxRecords';
import AmountRanges from './AmountRanges';
import BankruptcySuitStatus from './BankruptcySuitStatus';
import IncludeHolds from './IncludeHolds';
import OptionsSelected from './OptionsSelected';
import SpecificYearSelection from './SpecificYearSelection';

export const createPanelConfig = (workOrderEvent: IWorkOrderEvent) => {
    return [
        {
            value: 'options-selected',
            label: 'Options Selected',
            panelTitle: 'Options Selected',
            content: <OptionsSelected workOrderEvent={workOrderEvent} />
        },
        {
            value: 'bankruptcy-status',
            label: 'Status',
            panelTitle: 'Bankruptcy and Suit Status',
            content: <BankruptcySuitStatus workOrderEvent={workOrderEvent} />
        },
        {
            value: 'account-tax-records',
            label: 'Accounts',
            panelTitle: 'Accounts and Tax Records',
            content: <AccountsAndTaxRecords workOrderEvent={workOrderEvent} />
        },
        {
            value: 'holds',
            label: 'Holds',
            panelTitle: 'Include Accounts Holds',
            content: <IncludeHolds workOrderEvent={workOrderEvent} />
        },
        {
            value: 'amount-ranges',
            label: 'Amount Ranges',
            panelTitle: 'Amount Ranges',
            content: <AmountRanges workOrderEvent={workOrderEvent} />
        },
        {
            value: 'specific-year-selection',
            label: 'Year Selections',
            panelTitle: 'Specific Year Selection',
            content: <SpecificYearSelection workOrderEvent={workOrderEvent} />
        }
    ];
};
