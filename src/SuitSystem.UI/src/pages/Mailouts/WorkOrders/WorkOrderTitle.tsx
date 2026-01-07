import { ReactNode, useEffect, useState } from 'react';
import { useParams } from "react-router-dom";
import { useMailoutStore } from '../../../app/stores/mailoutStore';
import { IWorkOrder } from './WorkOrderTemplate/interface';
import {
    createWorkOrderSubtitle,
    createWorkOrderTabTitle,
    createWorkOrderTitle
} from './WorkOrderTemplate/utils';
import { useStore } from '../../../app/stores/store';
import Title from '../../../components/layout/Title';
import { RoutePath } from '../routes';
import { DocumentOnePageIcon, HistoryIcon } from '../../../components/icons';
import { useMailoutStyles } from '../styles';
import ActionBar from './WorkOrderTemplate/ActionBar';


const WorkOrderTitle = ({ title, action=<></>,
    nestedTabs
 }: { title?: string, action?: React.ReactNode, nestedTabs?: ReactNode }) => {
    const { id } = useParams<{ id: string }>();
    const { workOrderStore } = useMailoutStore();
    const [workOrder, setWorkOrder] = useState<IWorkOrder | undefined>(
        undefined
    );
    const className = useMailoutStyles();
    useEffect(() => {
        const getWorkOrder = async () => {
            if (id) {
                const workOrder = await workOrderStore.getWorkOrderById(id);
                setWorkOrder(workOrder);
                if (!workOrder) {
                    return;
                }
            }
        };
        getWorkOrder();
    }, [id]);

    const tabs = {
        config: [
            
                    {
                        route: `${RoutePath.WorkOrders}/${id}`,
                        name: 'Work Order',
                        icon: <DocumentOnePageIcon className={className.workOrderIcon} />
            
                    },
                    {
                        route: `${RoutePath.WorkOrders}/${id}/files`,
                        name: 'Files',
                        icon: <DocumentOnePageIcon className={className.workOrderIcon} />
                    },
                    {
                        route: `${RoutePath.WorkOrders}/${id}/event-history`,
                        name: 'Run History',
                        icon: <HistoryIcon className={className.workOrderIcon} />
                    },
                ]
    }

    return (
        <Title 
            title={{
                text: createWorkOrderTitle(workOrder),
                subtitle: createWorkOrderSubtitle(workOrder),
            }}
            actions={<ActionBar />}
            tabs={tabs}
            
            nestedTabs={nestedTabs}
            layout={{
                faviconName: 'work_order_favicon.png',
                tabTitle: createWorkOrderTabTitle(workOrder)
            }}
        />
    );
};
export default WorkOrderTitle;
