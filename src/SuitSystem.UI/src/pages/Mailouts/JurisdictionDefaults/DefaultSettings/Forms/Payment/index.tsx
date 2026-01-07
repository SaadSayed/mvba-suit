import Form from "../../../../../../components/Form";
import { PAYMENT_FORM_NAMES } from "./PAYMENT_FORM_NAMES";

const Payment = () => {
    return (<>
        <Form.TextArea 
            name={PAYMENT_FORM_NAMES.LetterName}    
            label="Letter Name"
        />
        <Form.TextArea 
            name={PAYMENT_FORM_NAMES.PayName}    
            label="Pay Name"
        />
        <Form.TextArea 
            name={PAYMENT_FORM_NAMES.PaymentInformation}    
            label="Payment Info"
        />
        <Form.TextArea
            name={PAYMENT_FORM_NAMES.ElectronicPayment}
            label="Electronic Payment"
        />
        <Form.TextArea
            name={PAYMENT_FORM_NAMES.PayInPerson}
            label="In Person Payment"
        />
        <Form.TextArea
            name={PAYMENT_FORM_NAMES.SpecialParagraph1}
            label={`Special Paragraph 1`}
        />
        <Form.TextArea
            name={PAYMENT_FORM_NAMES.SpecialParagraph2}
            label="Special Paragraph 2"
        />
    </>)
}
export default Payment;