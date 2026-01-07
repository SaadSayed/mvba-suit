import Form from '../../../../../../../components/Form';
import { ACCOUNT_OR_RECORD, INCLUDE_EXCLUDE_ONLY } from '../../../../../WorkOrders/constants';
import { FORM_NAMES } from './constants';
import { IAccountsAndTaxRecordsFormNames } from './interfaces';

const AccountsAndTaxRecords: React.FC = () => {
    return (
        <>
            <Form.RadioGroup<IAccountsAndTaxRecordsFormNames>
                label="Half Pay"
                name='HalfPayType'
                layout={'horizontal'}
                list={ACCOUNT_OR_RECORD}
            />
            <Form.RadioGroup<IAccountsAndTaxRecordsFormNames>
                label=" " // <-- Empty label for spacing
                name='HalfPayInclude'
                layout={'horizontal'}
                list={INCLUDE_EXCLUDE_ONLY}
            />
            <Form.RadioGroup<IAccountsAndTaxRecordsFormNames>
                label="Quarter Pay Accounts"
                name='QuarterPayType'
                layout={'horizontal'}
                list={ACCOUNT_OR_RECORD}
            />
            <Form.RadioGroup<IAccountsAndTaxRecordsFormNames>
                label=" " // <-- Empty label for spacing
                layout={'horizontal'}
                name='QuarterPayInclude'
                list={INCLUDE_EXCLUDE_ONLY}
            />
            <Form.CheckGroup<IAccountsAndTaxRecordsFormNames>
                label="Non-delinquent tax records"
                name='NonDeliquentTaxRecords'
               
                checkList={[
                    { label: 'Include', value: 'includeNonDeliquentTaxRecords' },
                ]}
            />
            <Form.CheckGroup<IAccountsAndTaxRecordsFormNames>
                label="Not Subject to attorney fees"
                name='NotSubjectToAttorneyFees'
                
                checkList={[
                    {
                        label: 'Include',
                        value: 'includeNotSubjectToAttorneyFees'
                    }
                ]}
            />
        </>
    );
};
export default AccountsAndTaxRecords;
