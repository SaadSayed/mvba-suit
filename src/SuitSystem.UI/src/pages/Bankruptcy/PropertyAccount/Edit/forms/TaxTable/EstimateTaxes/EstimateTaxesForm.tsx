import Form from '../../../../../../../components/Form';
import { IEstimateTaxesFormNames } from './interfaces';

export const EstimateTaxesForm = () => {
    return (<Form.InputContainer>
        <Form.Input<IEstimateTaxesFormNames>
            name="TaxYear"
            label="Tax Year"
        />

    </Form.InputContainer>)
}