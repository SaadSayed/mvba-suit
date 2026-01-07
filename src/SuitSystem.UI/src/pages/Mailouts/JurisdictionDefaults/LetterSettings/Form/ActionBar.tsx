import { Toolbar } from '@fluentui/react-components';
import { DeleteButton } from '../../../../../components/Toolbar/Components/DeleteButton';
import { useMailoutStore } from '../../../../../app/stores/mailoutStore';
import { useNavigate, useParams } from "react-router-dom";
import { NewButton } from '../../../../../components/Toolbar/Components/NewButton';
import { DocumentAddIcon } from '../../../../../components/icons';
import { useMailoutStyles } from '../../../styles';
import { useState } from 'react';

const ActionBar = () => {
    const [ isCreating, setCreating ] = useState(false);
    const { jurisdictionLetterStore, workOrderStore } = useMailoutStore();
    const { id, letterId } = useParams<{ id: string; letterId: string }>();
    const navigate = useNavigate();
    const styles = useMailoutStyles();
    const handleDelete = async () => {
        if (id && letterId) {
            await jurisdictionLetterStore.deleteLetter(letterId);
            navigate(`/mailouts/jurisdiction-defaults/${id}/letters`);
        }
    };

    const handleCreateWorkOrder = async () => {
        if (id && letterId) {
            setCreating(true);
            const workOrder = await workOrderStore.createWorkOrder(letterId);
            if (workOrder) {
                navigate(`/mailouts/work-orders/${workOrder.id}`);
            }
            setCreating(false);
        }
    };

    return (
        <>
            <Toolbar>
                <NewButton
                    onClick={handleCreateWorkOrder}
                    icon={<DocumentAddIcon className={styles.workOrderIcon} />}
                    tooltip={`Create Work Order using ${letterId} template`}
                    isLoading={isCreating}
                />
                <DeleteButton onClick={handleDelete} />
            </Toolbar>
        </>
    );
};
export default ActionBar;
