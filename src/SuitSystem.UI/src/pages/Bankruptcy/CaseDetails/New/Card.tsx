import { Card } from '@fluentui/react-components';
import { cardPanelStyles } from '../../../../components/CasePanel/CardPanel';
import CreateCaseForm from './form';
import { useStore } from '../../../../app/stores/store';
import { observer } from 'mobx-react-lite';
import ScrollPaddingSpacer from '../../../../components/layout/SideNav/ScrollPaddingSpacer';

const NewBankruptcyCard = () => {
    const styles = cardPanelStyles();
    const { layoutStore } = useStore();
    return (
        <div>
            <Card className={styles.card}
                style={{
                    width: `${layoutStore.fullCarddWidth}px`
                }}
            >
                <CreateCaseForm />
            </Card>
            <ScrollPaddingSpacer />
        </div>
    );
};
export default observer(NewBankruptcyCard);
