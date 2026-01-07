import Debug from 'debug';
import { useParams } from "react-router-dom";
import Form from '../../../../../components/Form';
import { IAmountTypeFormData } from './interfaces';
import { observer } from 'mobx-react-lite';
import useFormContext from '../../../../../hooks/useFormContext';
import { useSuitReferenceStore } from '../../../../../app/stores/suitReferenceStore/store';
const log = Debug('pages:reference:CoPlaintiffs:Edit:NewAmountType:NewForm');

const NewAction = () => {
    const { coPlaintiffStore } = useSuitReferenceStore();
    const { id } = useParams();

    const handleSubmit = async (data: IAmountTypeFormData) => {
        log('handleSubmit: ', data, id);
        if (!id) return;
        const updated = await coPlaintiffStore.createAmountType(data, id);
       // const { methods } = useFormContext();
    //    methods.reset({
    //        Description: '',
    //        Fee: '',
   //         Inactive: false
  //      });
    //    return updated;
    };

    return (
        <Form.ButtonContainer>
            <Form.SaveButton
                onSubmit={handleSubmit}
                isLoading={coPlaintiffStore.loadingAmountTypes}
            />
            <Form.ResetButton />
        </Form.ButtonContainer>
    );
};
export default observer(NewAction);
