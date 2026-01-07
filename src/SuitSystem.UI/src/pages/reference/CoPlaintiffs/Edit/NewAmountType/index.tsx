import NewAction from './NewAction';
import { NewButton } from '../../../../../components/Toolbar/Components/NewButton';
import Dialog from '../../../../../components/Dialog';
import { validation } from './validation';
import Form from '../../../../../components/Form';
import AmountTypeForm from './AmountTypeForm';
import { defaultValues } from './validation';
import { SpinButton } from '@fluentui/react-components';
import { observer } from 'mobx-react-lite';
import { useSuitReferenceStore } from '../../../../../app/stores/suitReferenceStore/store';
import useFormContext from '../../../../../hooks/useFormContext';
import { useEffect } from 'react';

const ResetForm = () => {
    const { methods } = useFormContext();
    useEffect(() => {
        if (methods.formState.isSubmitting === false) {
            methods.reset({
                Description: '',
                Fee: '',
                Inactive: false
            });
        }
    }, [methods.formState.isSubmitting]);

    return null;
};

const AddAmountType = () => {
    const { coPlaintiffStore } = useSuitReferenceStore();
    const isSaving = coPlaintiffStore.loadingAmountTypes;
    return (
        <>
            <Form.Context
                validation={validation}
                defaultValues={defaultValues}
                broadcastChannel={coPlaintiffStore.broadcastChannel}
                isModal
            >
                {isSaving ? (
                    <>
                        <SpinButton size="small" />
                        <ResetForm />
                    </>
                ) : (
                    <Dialog
                        button={<NewButton tooltip="Add Amount Type" />}
                        title={'Add Amount Type'}
                        content={<AmountTypeForm />}
                        actions={<NewAction />}
                    />
                )}
            </Form.Context>
        </>
    );
};
export default observer(AddAmountType);
