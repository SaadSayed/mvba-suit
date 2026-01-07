import { observer } from 'mobx-react-lite';
import Form from '../../../../../components/Form';
import { useBankruptcyCaseStore } from '../../../../../app/stores/bankruptcyCase/store';
import { IBankruptcyAttorneyFormNames } from '../../interfaces';

const ParticipantList = () => {
    const { participantStore } = useBankruptcyCaseStore();
    const list = participantStore.participantListOptions;
    return (
        <>
            <Form.List<IBankruptcyAttorneyFormNames>
                name="LinkedParticipants"
                label="Linked Participants"
                list={list}
            />
        </>
    );
};
export default observer(ParticipantList);
