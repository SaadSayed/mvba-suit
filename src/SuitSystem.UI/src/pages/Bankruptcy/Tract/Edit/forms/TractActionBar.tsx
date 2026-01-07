import { observer } from 'mobx-react-lite';
import { useBankruptcyCaseStore } from '../../../../../app/stores/bankruptcyCase/store';
import OldUIButton from '../../../controls/OldUIButton';
import ActionBar from '../ActionBar';

const TractActionBar = () => {
    const { tractStore } = useBankruptcyCaseStore();
    return (
        <>
            {tractStore.data.canEdit ? (
                <>
                    <ActionBar />
                </>
            ) : (
                <></>
            )}
        </>
    );
};
export default observer(TractActionBar);
