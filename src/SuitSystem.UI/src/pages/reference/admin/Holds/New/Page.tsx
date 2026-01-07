import { Card } from '@fluentui/react-components';
import { cardPanelStyles } from '../../../../../components/CasePanel/CardPanel';
import Form from '../../../../../components/Form';
import { HoldForm } from '../Edit/HoldForm';
import { IHoldEditForm } from '../Edit/interfaces';
import { defaultValues, validation } from '../Edit/validation';

interface IOwnProps {
    handleSubmit: (data: IHoldEditForm) => Promise<void>;
    loading: boolean;
}

const Page = (props: IOwnProps) => {
    const styles = cardPanelStyles();
    return (
        <>
            <Card className={styles.card}>
                <Form.Context<IHoldEditForm>
                    validation={validation}
                    defaultValues={defaultValues}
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
};
export default Page;
