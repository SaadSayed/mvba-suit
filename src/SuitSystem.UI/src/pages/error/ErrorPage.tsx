import Debug from 'debug';
import { Message } from './Message';
import { getErrorMessage, getErrorTitle } from './utils';
import { storage } from '../../app/stores/storage/storage';
import Form from '../../components/Form';
import * as yup from 'yup';
import { sendErrorReport } from '../../app/api/system/sendErrorReport';
import { MailRegular } from '@fluentui/react-icons';
import { cardPanelStyles } from '../../components/CasePanel/CardPanel';
import { Card } from '@fluentui/react-components';
import { useStore } from '../../app/stores/store';
import { useEffect } from 'react';
import { useNavigate } from "react-router-dom";
const log = Debug('Forbidden ERROR');

interface IErrorPageProps {
    type?: 'forbidden' | 'not-found';
}

const ErrorPage = (props: IErrorPageProps) => {
    const { layoutStore } = useStore();
    const currentState = window.history.state;
    log('currentState: ', currentState);
    const DEFAULT_MESSAGE = 'An unexpected error occured.';
    const lastGoodUrl = storage.get('lastGoodUrl');
    const lastErrorUrl = storage.get('lastErrorUrl');
    const badAPIUrl = storage.get('badAPIUrl');
    const title = props.type
        ? getErrorTitle(props.type)
        : currentState?.usr?.title
          ? currentState?.usr?.title
          : 'Error';
    const message = props.type
        ? getErrorMessage(props.type)
        : currentState?.usr?.message
          ? currentState?.usr?.message
          : DEFAULT_MESSAGE;

    const navigate = useNavigate();

    const handleSubmit = async (data: { Data: string }, apiUrl?: string) => {
        log('data: ', data);
        const url = apiUrl ?? window.location.href;
        await sendErrorReport({
            Url: url,
            Data: `version: ${layoutStore.version} \n\n API url: ${url} \n\n User Description: ${data.Data}`,
            ErrorMessage: message
        });
    };

    const handleUserSubmit = async (data: { Data: string }) => {
        log('User submitted data: ', data);
        const url = badAPIUrl ?? lastErrorUrl ?? window.location.href;
        await handleSubmit(data, url);
        navigate(lastGoodUrl ?? '/UI');
    };

    // Auto submit the error report incase the user does not submit it
    useEffect(() => {
        handleSubmit({ Data: '' });
    }, []);

    const styles = cardPanelStyles();


    return (
        <>
            <Message title={title} message={message} />
            <br />
            <Card className={styles.card}>
                <Form.Context
                    defaultValues={{
                        Data: '',
                        Info: 'Please provide any additional information that may help us resolve this issue.'
                    }}
                    validation={yup.object({
                        Data: yup.string()
                    })}
                >
                    <Form.InputContainer>
                        <Form.SubHeading text="Error Report" />
                        <Form.Span name="Info" />
                        <Form.Spacer />
                        <Form.TextArea
                            name="Data"
                            label="Message"
                            placeholder="Describe what you were doing when the error occurred."
                        />
                    </Form.InputContainer>
                    <Form.ButtonContainer>
                        <Form.SaveButton
                            text="Send Error Report"
                            icon={<MailRegular />}
                            onSubmit={handleUserSubmit}
                        />
                    </Form.ButtonContainer>
                </Form.Context>
            </Card>
        </>
    );
};
export default ErrorPage;
