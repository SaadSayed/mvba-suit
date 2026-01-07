import Form from '../../../../../../../components/Form';
import { ICalculateTaxesFormNames } from './interfaces';

export const CalculateTaxesForm = () => {
    return (<Form.InputContainer>
        <Form.MonthSelector<ICalculateTaxesFormNames>
            name="TaxCalculationMonth"
            label="Month"
        />
        <Form.Input<ICalculateTaxesFormNames>
            name="TaxCalculationYear"
            label="Year"
        />
    </Form.InputContainer>)
}