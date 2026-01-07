import { observer } from 'mobx-react-lite';
import { ICoPlaintiffAmountType } from '../../../../../app/interfaces/ICoPlaintiff';
import { validation } from '../NewAmountType/validation';
import { EditIcon } from '../../../../../components/icons';
import Dialog from '../../../../../components/Dialog';
import { SpinButton, ToolbarButton } from '@fluentui/react-components';
import Form from '../../../../../components/Form';
import AmountTypeForm from '../NewAmountType/AmountTypeForm';
import EditAction from './EditAction';
import { useSuitReferenceStore } from '../../../../../app/stores/suitReferenceStore/store';
const AmountTypeContextMenu = ({
    amountType
}: {
    amountType: ICoPlaintiffAmountType;
}) => {
    const { coPlaintiffStore } = useSuitReferenceStore();
    const defaultValues = {
        Description: amountType.description,
        Fee: amountType.fee,
        Inactive: amountType.inactive
    };
    if (coPlaintiffStore.loadingAmountTypes) {
        return <></>;
    }
    return (
        <Form.Context
            validation={validation}
            defaultValues={defaultValues}
            isModal
        >
            <Dialog
                button={coPlaintiffStore.loadingAmountTypes ? <SpinButton  size="small"    /> : <ToolbarButton icon={<EditIcon />}></ToolbarButton>}
                title={'Edit Amount Type'}
                content={<AmountTypeForm />}
                actions={
                    amountType ? <EditAction amountType={amountType} /> : <></>
                }
            />
        </Form.Context>
    );
};
export default observer(AmountTypeContextMenu);
