import { observer } from 'mobx-react-lite';
import Form from '../../../../components/Form';
import {
    INewspaperFormNames
} from './validation';

const NewspaperForm = () => {
    return (
        <>
            <Form.InputContainer>
                <Form.County
                    name={'PublicationCounty'}
                    placeholder="Required..."
                />
                <Form.TextBox<INewspaperFormNames>
                    label="Name"
                    name={'Name'}
                    placeholder="Required..."
                />
                <Form.Spacer />
                <Form.TextBox<INewspaperFormNames>
                    label="Publication Day(s)"
                    name={'PublicationDay'}
                />
                <Form.TextBox<INewspaperFormNames>
                    label="Contact"
                    name={'ContactName'}
                />
                <Form.Spacer />
                <Form.Address<INewspaperFormNames>
                    formEscapeField={'PhoneNumber'}
                    addressViewLabel={'Address'}
                />
                <Form.Spacer />
                <Form.PhoneWithExtension />
                <Form.FaxWithExtension />
                <Form.Email />
                <Form.Spacer />
                <Form.TextArea<INewspaperFormNames>
                    label="Comments"
                    name={'Comment'}
                    rows={6}
                />
            </Form.InputContainer>
        </>
    );
};
export default observer(NewspaperForm);
