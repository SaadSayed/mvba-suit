import {
    Button,
    Toolbar,
    ToolbarButton,
    Tooltip
} from '@fluentui/react-components';
import { DeleteButton } from '../../../../components/Toolbar/Components/DeleteButton';
import { useMailoutStore } from '../../../../app/stores/mailoutStore';
import { useNavigate, useParams } from "react-router-dom";
import NavItemRoute from '../../../../components/layout/SideNav/Menu/NavItemRoute';
import { RoutePath } from '../../routes';
import { AddCircleIcon } from '../../../../components/icons';
import { useMailoutStyles } from '../../styles';
import { useEffect, useState } from 'react';
import commonStore from '../../../../app/stores/commonStore';
import { validateWorkOrderTemplate } from './validation';
import { observer } from 'mobx-react-lite';

const ActionBar = () => {
    const { workOrderStore } = useMailoutStore();
    const { id } = useParams<{ id: string }>();
    const navigate = useNavigate();
    const className = useMailoutStyles();

    const handleDelete = async () => {
        if (id) {
            await workOrderStore.deleteWorkOrder(id);
            navigate('/mailouts/work-orders');
        }
    };

    const handleGenerate = async () => {
        navigate(`${RoutePath.WorkOrders}/${id}/generate-massmail`);
    };

    return (
        <>
            <Button
                aria-label="Generate Run"
                data-testid="New"
                icon={<AddCircleIcon className={className.workOrderIcon} />}
                onClick={handleGenerate}
            >
                Generate Run
            </Button>
            <DeleteButton onClick={handleDelete} />
        </>
    );
};
export default observer(ActionBar);
