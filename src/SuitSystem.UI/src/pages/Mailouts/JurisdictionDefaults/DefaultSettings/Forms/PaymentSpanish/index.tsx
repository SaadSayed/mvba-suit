import Form from "../../../../../../components/Form";
import { PAYMENT_FORM_NAMES } from "../Payment/PAYMENT_FORM_NAMES";

const PaymentSpanish = () => {
    return (<>
        <Form.TextArea 
            name={PAYMENT_FORM_NAMES.LetterNameSpanish}    
            label="Letter Name (español)"
        />
        <Form.TextArea 
            name={PAYMENT_FORM_NAMES.PaymentInformationSpanish}    
            label="Payment Info (español)"
        />
        <Form.TextArea
            name={PAYMENT_FORM_NAMES.ElectronicPaymentSpanish}
            label="Electronic Payment (español)"
        />
        <Form.TextArea
            name={PAYMENT_FORM_NAMES.PayInPersonSpanish}
            label="In Person Payment (español)"
        />
        <Form.TextArea
            name={PAYMENT_FORM_NAMES.SpecialParagraph1Spanish}
            label={`Special Paragraph 1 (español)`}
        />
        <Form.TextArea
            name={PAYMENT_FORM_NAMES.SpecialParagraph2Spanish}
            label="Special Paragraph 2 (español)"
        />
    </>)
}
export default PaymentSpanish;