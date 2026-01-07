import Spinner from '../../../../components/Spinner';
import { Text } from '@fluentui/react-components';
import Card, { cardTextStyles } from '../../../../components/ViewCard';
import {
    DisplayAddress,
    DisplayEmail,
    DisplayPhone
} from '../../../../components/CasePanel';
import { IBankruptcyAttorney } from '../interfaces';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { DeleteButton } from '../../../../components/Toolbar/Components/DeleteButton';
import { useLocation } from "react-router-dom";
import AlertPanel from '../../../../components/layout/Comment/AlertPanel';
import { observer } from 'mobx-react-lite';

const ViewCard = ({
    attorney,
    onSelect,
    isSelected
}: {
    attorney?: IBankruptcyAttorney;
    onSelect?: (id: string) => void;
    isSelected?: boolean;
}) => {
    const { attorneyStore } = useBankruptcyCaseStore();
    if (!attorney) return <Spinner />;
    const location = useLocation();
    const commentConfig = {
        path: `/bankruptcy/${attorney.bankruptcyCaseId}/attorneys/${attorney.id}`
    };
    const styles = cardTextStyles();
    return (
        <Card
            title={attorney?.name}
            style={{
                minWidth: '380px',
                width: '380px'
            }}
            route={`/bankruptcy/${attorney.bankruptcyCaseId}/attorneys/${attorney?.id}`}
            description={attorney?.firmName}
            onSelectionChange={
                onSelect ? () => onSelect(attorney?.id) : undefined
            }
            isSelected={isSelected}
            actionList={
                attorneyStore.data.canEdit ? (
                    <>
                        <DeleteButton
                            onClick={() =>
                                attorneyStore.deleteAttorney({
                                    ids: [attorney.id]
                                })
                            }
                            type="menu"
                            subtitle={`Are you sure you want to delete attorney ${attorney?.name}?`}
                        />
                    </>
                ) : undefined
            }
        >
     
                <DisplayAddress address={attorney?.address} />
                <DisplayEmail email={attorney?.email} />
                <DisplayPhone phone={attorney?.phone} />
                <DisplayPhone phone={attorney?.fax} label="Fax" />
                <AlertPanel commentConfig={commentConfig} />
           
        </Card>
    );
};
export default observer(ViewCard);
