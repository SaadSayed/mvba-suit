import Form from '../../../../components/Form';
import { ICommonBankruptcyAttorneyFormNames } from './interfaces';

const AttorneyForm = () => {
    return (
        <>
            <Form.Input<ICommonBankruptcyAttorneyFormNames>
                name="Name"
                label="Name"
            />
            <Form.Input<ICommonBankruptcyAttorneyFormNames>
                name="FirmName"
                label="Firm Name"
            />
            <Form.Email />
            <Form.PhoneWithExtension />
            <Form.FaxWithExtension />
            <Form.Spacer />
            <Form.Address addressViewLabel={'Address'} />
        </>
    );
};
export default AttorneyForm;
