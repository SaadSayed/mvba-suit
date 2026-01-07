import { Card } from '@fluentui/react-components';
import { IHold } from '../../../../../app/interfaces/IHold';
import { cardPanelStyles } from '../../../../../components/CasePanel/CardPanel';
import Form from '../../../../../components/Form';
import Spinner from '../../../../../components/Spinner';
import { HoldForm } from './HoldForm';
import { IHoldEditForm } from './interfaces';
import { getDefaults, validation } from './validation';

interface IOwnProps {
    hold?: IHold;
    handleSubmit: (data: IHoldEditForm) => Promise<void>;
    loadingInitial: boolean;
    loading: boolean;
    broadcastChannel?: BroadcastChannel;
}

const Page = (props: IOwnProps) => {
    if (!props.hold && (props.loadingInitial || props.loading)) {
        return (
            <>
                <Spinner />
            </>
        );
    } else if (props.hold) {
        const formDefaults = getDefaults(props.hold);
        const styles = cardPanelStyles();
        return (
            <>
                <Card className={styles.card}>
                    <Form.Context<IHoldEditForm>
                        validation={validation}
                        defaultValues={formDefaults}
                        broadcastChannel={props.broadcastChannel}
                    >
                        <HoldForm />
                        <Form.ButtonContainer>
                            <Form.SaveButton
                                onSubmit={props.handleSubmit}
                                isLoading={props.loading}
                            />
                            <Form.ResetButton />
                        </Form.ButtonContainer>
                    </Form.Context>
                </Card>
            </>
        );
    } else {
        return (
            <>
                <h3>Something went wrong.</h3>
            </>
        );
    }
};
export default Page;
