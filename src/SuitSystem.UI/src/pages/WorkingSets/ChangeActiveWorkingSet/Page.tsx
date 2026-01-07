import { observer } from "mobx-react-lite";
import ViewCard from "../../../components/ViewCard";
import * as yup from 'yup';
import Form from "../../../components/Form";
import { useStore } from "../../../app/stores/store";
import { FormWidth } from "../../../components/Form/interfaces";
import { validateRadio } from "../../../components/Form/validateSchema";

export const NAME = 'DefaultWorkingSetId';
const validationSchema = yup.object({
    DefaultWorkingSetId: validateRadio('A Working Set is required')
}).required();

type IFormData = yup.InferType<typeof validationSchema>

const Page = () => {
    const { userStore } = useStore();
    const { orderedWorkingSetsList, userSettings } = userStore;
    
    const defaultvalues: IFormData = {
        DefaultWorkingSetId: userSettings?.defaultWorkingSet.value ?? ''
    };

    const handleSubmit = (data: IFormData) => {
        userStore.setCurrentActiveWorkingSet(data.DefaultWorkingSetId);
    };

    return <>
            <ViewCard 
                title={'Change Active Working Set'}
                description=''
                isForm
            >
                <Form.Context<IFormData>
                    validation={validationSchema}
                    defaultValues={defaultvalues}
                >
                    <Form.InputContainer>
                    <Form.RadioGroup
                    label=""
                    name={NAME}
                    formWidth={FormWidth.XXLarge}
                    list={orderedWorkingSetsList}
                />
                    </Form.InputContainer>
                    <Form.ButtonContainer>
                        <Form.SaveButton onSubmit={handleSubmit} />
                        <Form.ResetButton />
                    </Form.ButtonContainer>
                </Form.Context>
            </ViewCard>
        </>
}
export default observer(Page);