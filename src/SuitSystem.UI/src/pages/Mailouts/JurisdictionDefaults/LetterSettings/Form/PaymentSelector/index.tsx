import Form from '../../../../../../components/Form';
import { IJurisdictionLetterFormNames } from '../interfaces';

const PaymentSelectorForm = () => {
    return (
        <>
            <Form.ToggleSelection<IJurisdictionLetterFormNames>
                name="PaymentInformation"
                label="Payment Info"
            />
            <Form.ToggleSelection<IJurisdictionLetterFormNames>
                name="ElectronicPayment"
                label="Electronic Payment"
            />
            <Form.ToggleSelection<IJurisdictionLetterFormNames>
                name="PayInPerson"
                label="In Person Payment"
            />
            <Form.ToggleSelection<IJurisdictionLetterFormNames>
                name="SpecialParagraph1"
                label={`Special Paragraph 1`}
            />
            <Form.ToggleSelection<IJurisdictionLetterFormNames>
                name="SpecialParagraph2"
                label="Special Paragraph 2"
            />
        </>
    );
};
export default PaymentSelectorForm;
