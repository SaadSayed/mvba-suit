import { observer } from 'mobx-react-lite';
import Form from '../../../../../components/Form';
import { IBankruptcyPropertyAccountFormNames } from '../../interfaces';
import { useStore } from '../../../../../app/stores/store';

const NewPropertyAccountForm = () => {
    const { commonStore } = useStore();
    return (
        <>
            <Form.Input<IBankruptcyPropertyAccountFormNames>
                name="AccountNumber"
                label="Account Number"
            />
            <Form.Input<IBankruptcyPropertyAccountFormNames>
                name="GeoNumber"
                label="Geo Number"
            />
            <Form.Select<IBankruptcyPropertyAccountFormNames>
                name="PropertyType"
                label="Property Type"
                list={commonStore.propertyTypesList}
            />
            <Form.Select<IBankruptcyPropertyAccountFormNames>
                name="Jurisdiction"
                label="Jurisdiction"
                 list={commonStore.jurisdictionsList}
            />
        </>
    );
};
export default observer(NewPropertyAccountForm);

