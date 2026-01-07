import { observer } from 'mobx-react-lite';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import List from '../../Participant/List/List';

const DebtorsPanel = () => {
    const { participantStore } = useBankruptcyCaseStore();
    return (
        <List
            autoResize
            hideToolbar
            hideFilter
            hideMultiSelect
            cardViewOnly
            participantList={participantStore.casePanelParticipantList}
        />
    );
};
export default observer(DebtorsPanel);
