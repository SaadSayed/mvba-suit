import List from './List';
import MassActionList from '../../MassAction/List';
import { useMailoutStore } from '../../../../app/stores/mailoutStore';
import { observer } from 'mobx-react-lite';
import Title from '../../../../components/layout/Title';

const JurisdictionDefaultsList = () => {
    const { jurisdictionDefaultStore } = useMailoutStore();
    const isMassAction =
        jurisdictionDefaultStore.jurisdictionDefaultSettings.viewMassEdit;

    return (
        <>
            <Title
                title={{
                    text: 'Jurisdiction Defaults'
                }}
                layout={{
                    faviconName: 'jurisdiction_default_favicon.png'
                }}
            />
            {isMassAction ? <MassActionList /> : <List />}
        </>
    );
};
export default observer(JurisdictionDefaultsList);
