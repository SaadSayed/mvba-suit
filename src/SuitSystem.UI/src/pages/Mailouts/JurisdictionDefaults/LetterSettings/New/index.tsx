import { Body1, Card } from '@fluentui/react-components';
import SetupForm from './SetupForm';
import { cardPanelStyles } from '../../../../../components/CasePanel/CardPanel';

const NewJurisdictionLetterDefault = () => {
    const styles = cardPanelStyles();

    return (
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
    );
};
export default NewJurisdictionLetterDefault;
