import Form from '../../../../components/Form';
import { ICommonBankruptcyTruseteeFormNames } from './interfaces';

const AttorneyForm = () => {
    return (
        <>
            <Form.Input<ICommonBankruptcyTruseteeFormNames>
                name="Name"
                label="Name"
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
