import { observer } from 'mobx-react-lite';
import Form from '../../../../../components/Form';
import { setupFormValidation } from './validation';
import { ISetupFormData } from './interfaces';
import Debug from 'debug';
import FormInputs from './FormInputs';
import { useNavigate } from "react-router-dom";
import { useMailoutStore } from '../../../../../app/stores/mailoutStore';

const log = Debug('pages:Mailouts:WorkOrders:WorkOrderTemplate:New:SetupForm');

const SetupForm = () => {
    const { jurisdictionLetterStore } = useMailoutStore();
    const navigate = useNavigate();
    const handleSubmit = async (data: ISetupFormData) => {
        const letter = await jurisdictionLetterStore.createLetter(data.JurisdictionDefault, data.JurisdictionLetterDefault);
        if (letter) {
            navigate(
                `/mailouts/jurisdiction-defaults/${letter.jurisdictionDefaultId}/letters/${letter.id}`
            );
        }
    };

    return (
        <>
            <Form.Context<ISetupFormData>
                defaultValues={{
                    JurisdictionDefault: '',
                    JurisdictionLetterDefault: ''
                }}
                validation={setupFormValidation}
            >
                <Form.InputContainer>
                    <FormInputs />
                </Form.InputContainer>
                <Form.ButtonContainer>
                    <Form.SaveButton
                        onSubmit={handleSubmit}
                        text=" Create Letter"
                   />
                </Form.ButtonContainer>
            </Form.Context>
        </>
    );
};
export default observer(SetupForm);
