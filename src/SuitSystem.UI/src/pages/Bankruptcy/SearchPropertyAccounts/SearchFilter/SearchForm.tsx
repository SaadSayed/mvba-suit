import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../app/stores/store';
import Form from '../../../../components/Form';
import { IBankruptcySearchPropertyAccountsFormNames } from '../interfaces';
import { KeyboardKey } from '../../../../app/utilities/keyPress/keyboardKey';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';

const SearchForm = () => {
    const { commonStore } = useStore();

    return (
        <>
            <Form.InputContainer>
                <Form.Select<IBankruptcySearchPropertyAccountsFormNames>
                    name="Jurisdiction"
                    label="Jurisdiction"
                    list={commonStore.jurisdictionsList}
                />
                <Form.Input<IBankruptcySearchPropertyAccountsFormNames>
                    name="Name"
                    label="Name"
                    placeholder="Enter Name"
                />
                <Form.Input<IBankruptcySearchPropertyAccountsFormNames>
                    name="AccountNumber"
                    label="Account Number"
                    placeholder="Enter Account Number"
                />
                <Form.Input<IBankruptcySearchPropertyAccountsFormNames>
                    name="GeoNumber"
                    label="Geo Number"
                    placeholder="Enter Geo Number"
                />
                <Form.Checkbox<IBankruptcySearchPropertyAccountsFormNames>
                    name="IncludeZeroDue"
                    label="Include Zero Due Accounts"
                />
            </Form.InputContainer>
        </>
    );
};
export default observer(SearchForm);
