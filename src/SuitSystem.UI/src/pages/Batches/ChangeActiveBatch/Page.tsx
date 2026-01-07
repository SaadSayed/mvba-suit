import { observer } from "mobx-react-lite";
import * as yup from 'yup';
import { useStore } from "../../../app/stores/store";
import Form from "../../../components/Form";
import { FormWidth } from "../../../components/Form/interfaces";
import ViewCard from "../../../components/ViewCard";

export const NAME = 'DefaultBatchId';
const validationSchema  = yup.object().shape({
    [NAME]: yup.string().nullable().required('A batch is required')
}).required();
interface FormData extends yup.InferType<typeof validationSchema> {}

const Page = () => {
    const { userStore } = useStore();
    const { orderedBatchList, userSettings } = userStore;

    const defaultValues: FormData = {
        [NAME]: userSettings?.defaultBatch?.value ?? ''
    };

    const handleSubmit = (data: FormData) => {
  
     userStore.setCurrentActiveBatch(data.DefaultBatchId);
    };

    return <>
            <ViewCard 
                title={'Change Active Batch'}
                description=''
                isForm
            >
                <Form.Context<FormData>
                    validation={validationSchema}
                    defaultValues={defaultValues}
                >
                    <Form.InputContainer>
                    <Form.RadioGroup
                    label=""
                    name={NAME}
                    formWidth={FormWidth.XXLarge}
                    list={orderedBatchList}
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