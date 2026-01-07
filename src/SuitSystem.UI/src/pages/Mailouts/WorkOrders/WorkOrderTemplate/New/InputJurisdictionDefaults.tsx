import { observer } from 'mobx-react-lite';
import { useMailoutStore } from '../../../../../app/stores/mailoutStore';
import Form from '../../../../../components/Form';
import { SETUP_FORM_NAMES } from './validation';

const InputJurisdictionDefaults = () => {
    const { jurisdictionDefaultStore } =
        useMailoutStore();
    return (
        <Form.Select
            name={SETUP_FORM_NAMES.JURISDICTION}
            label="Jurisdiction"
            list={jurisdictionDefaultStore.jurisdictionList}
        />
    );
};
export default observer(InputJurisdictionDefaults);
