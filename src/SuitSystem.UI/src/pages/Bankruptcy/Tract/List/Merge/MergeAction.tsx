import { useBankruptcyCaseStore } from "../../../../../app/stores/bankruptcyCase/store";
import { IMergeTractsFormData } from "./interfaces";
import useFormContext from '../../../../../hooks/useFormContext';
import Form from '../../../../../components/Form';
import { observer } from "mobx-react-lite";
interface IOwnProps {
    tractIds: string[];
}

const MergeAction = (props: IOwnProps) => {
    const { tractStore } = useBankruptcyCaseStore();

    const handleSubmit = (data: IMergeTractsFormData) => {
        tractStore.mergeTracts(props.tractIds, data.PropertyDescription);
        const { methods } = useFormContext();
        methods.reset({
            PropertyDescription: "",
        });
        return;
    };
        return (
            <Form.ButtonContainer>
                <Form.SaveButton
                    onSubmit={handleSubmit}
                    isLoading={tractStore.isSplittingOrMerging}
                    text="Update"
                />
            </Form.ButtonContainer>
        );
}
export default observer(MergeAction);