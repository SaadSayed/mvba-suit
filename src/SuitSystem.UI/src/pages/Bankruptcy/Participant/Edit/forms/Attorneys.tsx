import { observer } from 'mobx-react-lite';
import Form from '../../../../../components/Form';
import { IBankruptcyParticipantFormNames } from '../../interfaces';
import { useBankruptcyCaseStore } from '../../../../../app/stores/bankruptcyCase/store';
import useGlobalFormContext from '../../../../../hooks/useFormContext';

const Attorneys = () => {
    const { attorneyStore } = useBankruptcyCaseStore();
    const { currentValues } = useGlobalFormContext();

    const list = attorneyStore.attorneyListOptions;
    return (
        <>
            <Form.Checkbox<IBankruptcyParticipantFormNames>
                label="Pro Se"
                name="ProsSe"
                hideIfFalse
            />
            {currentValues.ProsSe === false && (
                <>
                    <Form.List<IBankruptcyParticipantFormNames>
                        name="LinkedAttorneys"
                        label="Linked Attorneys"
                        list={list}
                    />
                </>
            )}
        </>
    );
};
export default observer(Attorneys);
