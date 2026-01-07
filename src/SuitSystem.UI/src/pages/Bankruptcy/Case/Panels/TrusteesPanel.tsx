import { observer } from 'mobx-react-lite';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import List from '../../Participant/List/List';

const TrusteesPanel = () => {
    const { participantStore } = useBankruptcyCaseStore();
    return (
        <List
            hideToolbar
            autoResize
            hideFilter
            hideMultiSelect
            participantList={participantStore.trusteeAndClaimAgentList}
            cardViewOnly
        />
    );
};
export default observer(TrusteesPanel);
