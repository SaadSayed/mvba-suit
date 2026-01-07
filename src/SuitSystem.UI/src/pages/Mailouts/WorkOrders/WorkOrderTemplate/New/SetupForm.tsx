import { observer } from 'mobx-react-lite';
import { useMailoutStore } from '../../../../../app/stores/mailoutStore';
import Form from '../../../../../components/Form';
import { setupFormValidation } from './validation';
import { ISetupFormData } from './interfaces';
import Debug from 'debug';
import { useState } from 'react';
import FormInputs from './FormInputs';
import { useNavigate } from "react-router-dom";
import { SaveIcon } from '../../../../../components/icons';
import { SkeletonItem } from '@fluentui/react-components';

const log = Debug('pages:Mailouts:WorkOrders:WorkOrderTemplate:New:SetupForm');

const SetupForm = () => {
    const navigate = useNavigate();
    const [isLoading, setLoading] = useState(false);
    const { workOrderStore } = useMailoutStore();
    const handleSubmit = async (data: ISetupFormData) => {
        log('handleSubmit', data);
        setLoading(true);
        const workOrder = await workOrderStore.createWorkOrder(data.JurisdictionLetterDefault);
        setLoading(false);
        navigate(`/mailouts/work-orders/${workOrder?.id}`);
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
                    {isLoading ? <SkeletonItem size={24} /> : <FormInputs />}
                </Form.InputContainer>
                <Form.ButtonContainer>
                    <Form.SaveButton
                        icon={<SaveIcon />}
                        onSubmit={handleSubmit}
                        text="Create Work Order"
                    />
                </Form.ButtonContainer>
            </Form.Context>
        </>
    );
};
export default observer(SetupForm);
