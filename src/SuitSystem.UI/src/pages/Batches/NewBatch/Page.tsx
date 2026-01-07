import { useNavigate } from "react-router-dom";
import { useStore } from '../../../app/stores/store';

import Form from '../../../components/Form';
import ViewCard from '../../../components/ViewCard';
import * as yup from 'yup';
import { validateCheckbox, validateCheckGroup, validateInput } from '../../../components/Form/validateSchema';

export const FORM_NAMES = {
    NAME: 'Name',
    DESCRIPTION: 'Description',
    IS_DEFAULT: 'IsDefault'
};

const validation = yup
    .object({
        Name: validateInput('A batch name is required'),
        Description: validateInput(),
        IsDefault: validateCheckbox()
    })
    .required();

type FormData = yup.Asserts<typeof validation>;
type FormNames = keyof FormData;

const defaultValues: FormData = {
    Name: '',
    Description: '',
    IsDefault: true
};

const Page = () => {
    const { userStore } = useStore();
    const navigate = useNavigate();
    const handleSubmit = (data: FormData) => {
        userStore.createNewBatch(data);
        navigate('/batches/change-active-batch');
    };
    return (
        <>
            <ViewCard title={'Add New Batch'} description="" isForm>
                <Form.Context<FormData>
                    validation={validation}
                    defaultValues={defaultValues}
                >
                    <Form.InputContainer>
                        <Form.TextBox<FormNames> name="Name" label="Name" />
                        <Form.TextArea<FormNames>
                            name="Description"
                            label="Description"
                        />
                        <Form.Checkbox<FormNames>
                            name="IsDefault"
                            label="Active"
                        />
                    </Form.InputContainer>
                    <Form.ButtonContainer>
                        <Form.SaveButton onSubmit={handleSubmit} />
                        <Form.ResetButton />
                    </Form.ButtonContainer>
                </Form.Context>
            </ViewCard>
        </>
    );
};
export default Page;
