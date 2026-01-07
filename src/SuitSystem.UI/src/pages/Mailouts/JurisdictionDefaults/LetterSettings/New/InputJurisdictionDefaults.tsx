import { observer } from 'mobx-react-lite';
import { useMailoutStore } from '../../../../../app/stores/mailoutStore';
import Form from '../../../../../components/Form';
import { ISetupFormNames } from './interfaces';

const InputJurisdictionDefaults = () => {
    const { jurisdictionDefaultStore, jurisdictionLetterStore } =
        useMailoutStore();
    return (
        <Form.Select<ISetupFormNames>
            name="JurisdictionDefault"
            label="Jurisdiction"
            list={jurisdictionDefaultStore.jurisdictionList}
        />
    );
};
export default observer(InputJurisdictionDefaults);
