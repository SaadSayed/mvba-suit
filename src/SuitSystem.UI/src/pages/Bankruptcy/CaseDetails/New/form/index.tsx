import {
    IBankruptcyCreateCaseFormData,
    IBankruptcyCreateCaseFormNames
} from '../../interfaces';
import { Button } from '@fluentui/react-components';
import { STATE_LIST } from '../../../../../app/constants/STATE_LIST';
import Form from '../../../../../components/Form';
import { FORM_DEFAULTS } from './FORM_DEFAULTS';
import { createCaseValidationSchema } from '../validation';
import { useBankruptcyCaseStore } from '../../../../../app/stores/bankruptcyCase/store';
import { useNavigate } from "react-router-dom";
import NavItemLink from '../../../../../components/layout/SideNav/Menu/NavItemLink';
import CourtDistricts from '../../Edit/form/CourtDistricts';
import CourtDivisions from '../../Edit/form/CourtDivisions';
import { KeyboardKey } from '../../../../../app/utilities/keyPress/keyboardKey';
import CreateCaseForm from './CreateCaseForm';

const NewForm = () => {
    const { caseDetailsStore } = useBankruptcyCaseStore();
      const { isView, currentValues, methods } = Form.useFormContext();
    const navigate = useNavigate();
    const handleSubmit = async (data: IBankruptcyCreateCaseFormData) => {
        const caseDetails = await caseDetailsStore.createCase(data);
        if (caseDetails && caseDetails.id) {
            navigate(`/bankruptcy/${caseDetails.id}`);
        } else {
            throw new Error('Failed to create case');
        }
    };


    return (
        <>
            <Form.Context<IBankruptcyCreateCaseFormData>
                defaultValues={FORM_DEFAULTS}
                validation={createCaseValidationSchema}
            >
                <CreateCaseForm />
                <Form.ButtonContainer>
                    <Form.SaveButton
                        onSubmit={handleSubmit}
                        isLoading={caseDetailsStore.loading}
                        text="Create Case"
                    />
                </Form.ButtonContainer>
            </Form.Context>
        </>
    );
};
export default NewForm;
