import NewPropertyAccountForm from './NewPropertyAccountForm';
import TaxTables from './TaxTables';

/**
 * The tax tables don't fit well with the rhs page nav. 
 * For now, we will not usre this config. 
 */
export const propertyAccountPanelConfig = [
    {
        value: 'propertyAccount',
        label: 'Property Account',
        panelTitle: 'Property Account',
        content: <NewPropertyAccountForm />
    },
    {
        value: 'comments',
        label: 'Comments',
        panelTitle: 'Comments',
        content: <></>,
        commentConfig: {
            isFullPage: true
        }
    },
    {
        value: 'taxRecords',
        label: 'Tax Records',
        panelTitle: 'Tax Records',
        content: <TaxTables />
    }
];
