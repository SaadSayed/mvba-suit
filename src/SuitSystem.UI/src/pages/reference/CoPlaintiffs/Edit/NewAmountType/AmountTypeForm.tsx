import Form from '../../../../../components/Form';
import Debug from 'debug';
import { IAmountTypeFormNames } from './interfaces';

export const AmountTypeForm = () => {
    return (
        <>
            <Form.InputContainer>
                <Form.TextBox<IAmountTypeFormNames>
                    name="Description"
                    label="Description:"
                    placeholder="Required..."
                />
                <Form.TextBox<IAmountTypeFormNames>
                    name="Fee"
                    label="Fee (%):"
                    formWidth="100px"
                />
                <Form.Checkbox<IAmountTypeFormNames> name="Inactive" label="Inactive:" />
            </Form.InputContainer>
        </>
    );
};
export default AmountTypeForm;
