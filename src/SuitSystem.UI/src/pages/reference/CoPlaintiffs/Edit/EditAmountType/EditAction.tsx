import Form from '../../../../../components/Form';
import { ICoPlaintiffAmountType } from '../../../../../app/interfaces/ICoPlaintiff';
import { IAmountTypeFormData } from '../NewAmountType/interfaces';
import { observer } from 'mobx-react-lite';
import { useSuitReferenceStore } from '../../../../../app/stores/suitReferenceStore/store';

export const EditAction = ({
    amountType
}: {
    amountType: ICoPlaintiffAmountType;
}) => {
    const { coPlaintiffStore } = useSuitReferenceStore();

    const handleSubmit = (data: IAmountTypeFormData) => {
        const updated = coPlaintiffStore.updateAmountType(
            data,
            amountType.id,
            amountType.coPlaintiffId
        );
        const { methods } = Form.useFormContext();
        methods.reset({
            Description: '',
            Fee: '',
            Inactive: false
        });
        return updated;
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
export default observer(EditAction);
