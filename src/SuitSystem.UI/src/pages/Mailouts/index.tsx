import { Card, Subtitle2 } from '@fluentui/react-components';
import { cardPanelStyles } from '../../components/CasePanel/CardPanel';
import WorkOrderSearchHistory from './controls/WorkOrderSearchHistory';
import { useStore } from '../../app/stores/store';

const WorkOrderList = () => {
    const styles = cardPanelStyles();
    const { layoutStore } = useStore();

    const width = layoutStore.fullCarddWidth
    return (
        <>
            <Card className={styles.card} style={{ width }}>
                <Subtitle2>Recent Work Orders</Subtitle2>
                <WorkOrderSearchHistory />
            </Card>
        </>
    );
};
export default WorkOrderList;
