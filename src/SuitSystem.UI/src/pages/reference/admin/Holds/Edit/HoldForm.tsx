
import Form from '../../../../../components/Form';
import { IHoldFormNames } from './interfaces';

export const HoldForm = () => {
    return (
        <Form.InputContainer>
            <Form.TextBox<IHoldFormNames> name="Name" label="Name" />
            <Form.TextBox<IHoldFormNames>
                name="Description"
                label="Description"
            />
            <Form.Spacer />
            <Form.TextBox<IHoldFormNames> name="HoldCode" label="Hold Code" />
            <Form.Span<IHoldFormNames> name="Priority" label="Priority" />
            <Form.Spacer />
            <Form.Checkbox<IHoldFormNames>
                name="ReportingOnly"
                label="Reporting Only"
            />
            <Form.Checkbox<IHoldFormNames>
                name="IsDataload"
                label="Dataload Only"
            />
        </Form.InputContainer>
    );
};
