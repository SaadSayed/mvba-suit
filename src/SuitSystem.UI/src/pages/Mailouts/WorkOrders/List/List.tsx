import {
    TableCellActions,
    TableCellLayout,
    TableColumnDefinition,
    createTableColumn
} from '@fluentui/react-components';
import { format } from 'date-fns';
import { observer } from 'mobx-react-lite';
import { useMailoutStore } from '../../../../app/stores/mailoutStore';
import DataGridLink from '../../../../components/DataGrid/Components/DataGridLink';
import { DocumentIcon } from '../../../../components/icons/DocumentIcon';
import { RoutePath } from '../../routes';
import { useMailoutStyles } from '../../styles';
import Filter from './Filter';
import { IWorkOrderListItem } from './interfaces';
import WorkOrderHeader, { useWorkOrderHeaderStyles } from '../../../../components/DataGrid/Components/ColumnHeaders/WorkOrderHeader';
import { Number } from '../../../../components/typography/Number';
import RightAlign from '../../../../components/DataGrid/Components/RightAlign';
import StatusBadge from './StatusBadge';
import { getItemArray } from './getItemArray';
import ActionMenu from './ActionMenu';
import { DataGrid } from '../../../../components/DataGrid';

const List = () => {
    const className = useMailoutStyles();
    const { workOrderStore } = useMailoutStore();
    const styles = useWorkOrderHeaderStyles();
    const items: IWorkOrderListItem[] = workOrderStore.WorkOrderList;
    const { pagination, setPageNumber } = workOrderStore;
    const defaultSearchTerm = workOrderStore.workOrderSearch.searchTerm;

    const columns: TableColumnDefinition<IWorkOrderListItem>[] = [
        createTableColumn<IWorkOrderListItem>({
            columnId: 'jurisdictionName',
            renderHeaderCell: () => {
                const sortParam = 'JurisdictionName';
                return (
                    <WorkOrderHeader
                        setSortBy={() => workOrderStore.setSortBy(sortParam)}
                        name="Jurisdiction Name"
                        sortParam={sortParam}
                    />
                );
            },
            renderCell: (item) => {
                const ROUTE = `${RoutePath.WorkOrders}/${item.id}`;
                return (
                    <TableCellLayout
                        media={
                            <DocumentIcon className={className.workOrderIcon} />
                        }
                        truncate
                        appearance="primary"
                    >
                        <DataGridLink to={ROUTE}>
                            {item.jurisdictionName}
                        </DataGridLink>
                        <TableCellActions>
                            <ActionMenu workOrder={item} />
                        </TableCellActions>
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IWorkOrderListItem>({
            columnId: 'letterTemplate',
            renderHeaderCell: () => {
                const sortParam = 'LetterTemplate';
                return (
                    <>
                        <WorkOrderHeader
                            setSortBy={() =>
                                workOrderStore.setSortBy(sortParam)
                            }
                            name="Letter Template"
                            sortParam={sortParam}
                        />
                    </>
                );
            },
            renderCell: (item) => {
                return <>{item.letterTemplateName}</>;
            }
        }),
        createTableColumn<IWorkOrderListItem>({
            columnId: 'letterDate',
            renderHeaderCell: () => {
                const sortParam = 'LetterDate';
                return (
                    <WorkOrderHeader
                        setSortBy={() => workOrderStore.setSortBy(sortParam)}
                        name="Letter Date"
                        sortParam={sortParam}
                    />
                );
            },
            renderCell: (item) => {
                return (
                    <>
                        {item.letterDate
                            ? format(item.letterDate, 'MM/dd/yyyy')
                            : ''}
                    </>
                );
            }
        }),
        createTableColumn<IWorkOrderListItem>({
            columnId: 'letterCount',
            renderHeaderCell: () => {
                return <div className={styles.button}><RightAlign>Letter Count</RightAlign></div>;
            },
            renderCell: (item) => {
                if (item.letterCount === '0' || !item.eventId) {
                    return <RightAlign>0</RightAlign>;
                }
                return (
                    <RightAlign>
                        <DataGridLink
                            to={`${RoutePath.WorkOrders}/${item.id}/event-history/${item.eventId}/subjurisdiction-tax-table`}
                        >
                            <Number value={item.letterCount} />
                        </DataGridLink>
                    </RightAlign>
                );
            }
        }),
        createTableColumn<IWorkOrderListItem>({
            columnId: 'propertyCount',
            renderHeaderCell: () => {
                return <div className={styles.button}><RightAlign>Property Count</RightAlign></div>;
            },
            renderCell: (item) => {
                if (item.propertyCount === '0' || !item.eventId) {
                    return <RightAlign>0</RightAlign>;
                }
                return (
                    <RightAlign>
                        <DataGridLink
                            to={`${RoutePath.WorkOrders}/${item.id}/event-history/${item.eventId}/property-accounts-table`}
                        >
                            <Number value={item.propertyCount} />
                        </DataGridLink>
                    </RightAlign>
                );
            }
        }),
        createTableColumn<IWorkOrderListItem>({
            columnId: 'status',
            renderHeaderCell: () => {
                const sortParam = 'Status';
                return (
                    <WorkOrderHeader
                        setSortBy={() => workOrderStore.setSortBy(sortParam)}
                        name="Status"
                        sortParam={sortParam}
                    />
                );
            },
            renderCell: (item) => {
                return (
                    <TableCellLayout truncate>
                        <StatusBadge status={item.status} /> {item.status}
                    </TableCellLayout>
                );
            }
        })
    ];

    const columnSizingOptions = {
        jurisdictionName: {
            minWidth: 100,
            idealWidth: 300,
            maxWidth: 600
        },
        letterTemplateName: {
            minWidth: 100,
            idealWidth: 200,
            maxWidth: 300
        },
        letterDate: {
            minWidht: 100,
            idealWidth: 150,
            maxWidth: 200
        },
        propertyCount: {
            minWidth: 100,
            idealWidth: 150,
            maxWidth: 200
        },
        letterCount: {
            minWidth: 100,
            idealWidth: 150,
            maxWidth: 200
        },
        status: {
            minWidth: 100,
            idealWidth: 250,
            maxWidth: 300
        }
    };

    return (
        <>
            <DataGrid<IWorkOrderListItem>
                items={items}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                toolbar={{ action: <Filter /> }}
                pagination={{ pagination, onPageChange: setPageNumber }}
                filter={{ onAdvanceSearch: workOrderStore.setSearchTerm, defaultSearchTerm: defaultSearchTerm }}
                csv={{ getItemArray }}
                loading={{ isLoading: workOrderStore.isLoading }}
            />
        </>
    );
};
export default observer(List);