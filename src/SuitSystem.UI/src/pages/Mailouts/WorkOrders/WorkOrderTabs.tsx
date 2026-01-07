import { RoutePath } from '../routes';
import { useParams } from "react-router-dom";
import {
    AddCircleIcon,
    AddIcon,
    DocumentOnePageIcon,
    FileIcon,
    HistoryIcon
} from '../../../components/icons';
import { makeStyles, tokens } from '@fluentui/react-components';
import NavItemRoute from '../../../components/layout/SideNav/Menu/NavItemRoute';
import TabLinkList from '../../../components/layout/SideNav/Tab/TabLinkList';
import { useMailoutStyles } from '../styles';



const WorkOrderTabs = () => {
    const className = useMailoutStyles();
    const { id } = useParams<{ id: string }>();

    const config = [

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

 return (
        <>
            <TabLinkList config={config} />
        </>
    );
};
export default WorkOrderTabs;
