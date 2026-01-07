import {
    DocumentOnePageIcon,
    FormIcon,
    FormMultipleIcon,
    HistoryIcon
} from '../../../../components/icons';
import { RoutePath } from '../../routes';
import { useParams } from "react-router-dom";
import { memo } from 'react';
import { useMailoutStyles } from '../../styles';
import TabLinkList from '../../../../components/layout/SideNav/Tab/TabLinkList';

export const WorkOrderNestedTabMenu = memo(() => {
    const styles = useMailoutStyles();
    const { id, workOrderEventId } = useParams<{
        id: string;
        workOrderEventId: string;
    }>();
    const routeDetails = `${RoutePath.WorkOrders}/${id}/event-history/${workOrderEventId}`;
    const subjurisdictionTotals = `${RoutePath.WorkOrders}/${id}/event-history/${workOrderEventId}/subjurisdiction-tax-table`;
    const propertyAccounts = `${RoutePath.WorkOrders}/${id}/event-history/${workOrderEventId}/property-accounts-table`;
    const config = [
        {
            route: routeDetails,
            name: 'Mailout Details',
            icon: <FormIcon className={styles.workOrderIcon} />
        },
        {
            route: subjurisdictionTotals,
            name: 'Subjurisdiction Totals',
            icon: <FormMultipleIcon className={styles.workOrderIcon} />
        },
        {
            route: propertyAccounts,
            name: 'Property Accounts',
            icon: <FormMultipleIcon className={styles.workOrderIcon} />
        }
    ];

    return (
        <>
            <TabLinkList config={config} />
        </>
    );
});
