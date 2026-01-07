import { observer } from 'mobx-react-lite';
import Form from '../../../../../components/Form';
import { IBankruptcyPropertyAccountFormNames } from '../../interfaces';
import { useStore } from '../../../../../app/stores/store';

const PropertyAccountForm = () => {
    const { commonStore } = useStore();

    return (
        <>
            <Form.Input<IBankruptcyPropertyAccountFormNames>
                name="AccountNumber"
                label="Account Number"
                 formWidth={"300px"}
            />
            <Form.Input<IBankruptcyPropertyAccountFormNames>
                name="GeoNumber"
                label="Geo Number"
                formWidth={"300px"}
            />
            <Form.Select<IBankruptcyPropertyAccountFormNames>
                name="PropertyType"
                label="Property Type"
                list={commonStore.propertyTypesList}
                isViewOnly
            />
            <Form.Select<IBankruptcyPropertyAccountFormNames>
                name="Jurisdiction"
                label="Jurisdiction"
                list={commonStore.jurisdictionsList}
                isViewOnly
            />
        </>
    );
};
export default observer(PropertyAccountForm);
