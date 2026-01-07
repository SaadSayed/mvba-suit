import { useMailoutStore } from '../../../../app/stores/mailoutStore';
import ContextButton from '../../../../components/ContextMenu/ContextButton';
import { DeleteButton } from '../../../../components/Toolbar/Components/DeleteButton';
import { IWorkOrderListItem } from './interfaces';

interface ActionMenuProps {
    workOrder: IWorkOrderListItem;
}

const ActionMenu = (props: ActionMenuProps) => {
    const { workOrderStore } = useMailoutStore();
    return (
        <>
            <ContextButton
                menuList={
                    <DeleteButton
                        onClick={() =>
                            workOrderStore.deleteWorkOrder(props.workOrder.id)
                        }
                        type="menu"
                        subtitle={`Are you sure you want to delete ${props.workOrder.jurisdictionName}?`}
                    />
                }
            />
        </>
    );
};
export default ActionMenu;
