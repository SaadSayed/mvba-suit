import { Body1, Card } from '@fluentui/react-components';
import SetupForm from './SetupForm';
import { cardPanelStyles } from '../../../../../components/CasePanel/CardPanel';
import Title from '../../../../../components/layout/Title';

const NewWorkOrderTemplate = () => {
    const styles = cardPanelStyles();

    return (<>
        <Title
            title={{ text: 'New Work Order' }}
            layout={{
                faviconName: 'work_order_favicon.png',
                tabTitle: 'New'
            }}
        />
        <Card
            className={styles.card}
            style={{
                maxWidth: '800px',
                height: '250px'
            }}
        >
            <Body1>
                Select a jurisdiction and letter template to continue.
            </Body1>
            <br />
            <SetupForm />
            <div
                style={{
                    height: '50px'
                }}
            />
        </Card>
    </>);
};
export default NewWorkOrderTemplate;
