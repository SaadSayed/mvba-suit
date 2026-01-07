import { IJurisdictionLetter, IJurisdictionLetterSetup } from "../interfaces";
import ActionBar from "./ActionBar";
import Address from "./Address";
import PaymentSelectorForm from "./PaymentSelector";
import Processing from "./Processing";
import SpanishPaymentSelectorForm from "./SpanishPaymentSelector";


export const createPanelConfig = ({
    letter,
}: {
    letter?: IJurisdictionLetter;

}) => {
    return [
        {
            value: 'address',
            label: 'Address',
            panelTitle: 'Address',
            content: <Address letter={letter} />,
            action: <ActionBar />
        },
        {
            value: 'payment',
            label: 'Payment',
            panelTitle: 'Payment Information',
            content: <PaymentSelectorForm />
        },
        ...(letter?.includeSpanishPayment ? [{
            value: 'payment-spanish',
            label: 'Payment (Spanish)',
            panelTitle: 'Payment Information (Spanish)',
            content: <SpanishPaymentSelectorForm />
        }] : []),
        {
            value: 'processing',
            label: 'Processing',
            panelTitle: 'Processing Defaults',
            content: <Processing />
        }
    ]
}