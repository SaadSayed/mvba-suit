import Form from '../../../../../../components/Form';
import { IJurisdictionLetterFormNames } from '../interfaces';

const SpanishPaymentSelectorForm = () => {
    return (
        <>
            <Form.ToggleSelection<IJurisdictionLetterFormNames>
                name="PaymentInformationSpanish"
                label="Payment Info (español)"
            />
            <Form.ToggleSelection<IJurisdictionLetterFormNames>
                name="ElectronicPaymentSpanish"
                label="Electronic Payment (español)"
            />
            <Form.ToggleSelection<IJurisdictionLetterFormNames>
                name="PayInPersonSpanish"
                label="In Person Payment (español)"
            />
            <Form.ToggleSelection<IJurisdictionLetterFormNames>
                name="SpecialParagraph1Spanish"
                label={`Special Paragraph 1 (español)`}
            />
            <Form.ToggleSelection<IJurisdictionLetterFormNames>
                name="SpecialParagraph2Spanish"
                label="Special Paragraph 2 (español)"
            />
        </>
    );
};
export default SpanishPaymentSelectorForm;
