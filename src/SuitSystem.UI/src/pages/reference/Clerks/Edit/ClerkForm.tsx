import Debug from 'debug';
import Form from '../../../../components/Form';
import { IClerkFormNames } from './interfaces';
import { useLocation, useParams } from 'react-router-dom';
import UpdatedByFooter from './UpdatedByFooter';
const log = Debug('pages;Clerk:Edit:Form');

const ClerkForm = () => {
    const { id } = useParams();
    const location = useLocation();
    const isNew = location.pathname.includes('new');
    return (
        <>
            {id ? (
                <>
                    <Form.Span<IClerkFormNames>
                        id="County"
                        label={'County'}
                        name="ClerkCounty"
                    />
                    <Form.Span<IClerkFormNames>
                        label={'Clerk Type'}
                        name="ClerkType"
                        id="clerkType"
                    />
                </>
            ) : (
                <>
                    <Form.County<IClerkFormNames>
                        id="County"
                        name="ClerkCounty"
                        placeholder="Required..."
                    />
                    <Form.ClerkType placeholder="Required..." />
                </>
            )}
            <Form.CourtesyTitle />
            <Form.TextBox<IClerkFormNames>
                name="Name"
                label="Name"
                placeholder="Required..."
            />
            <Form.Spacer />
            <Form.Address<IClerkFormNames>
                formEscapeField="PhoneNumber"
                addressViewLabel={'Address'}
            />
            <Form.Spacer />
            <Form.PhoneWithExtension<IClerkFormNames> />
            <Form.FaxWithExtension<IClerkFormNames> />
            {isNew ? <></> : <UpdatedByFooter />}
        </>
    );
};
export default ClerkForm;
