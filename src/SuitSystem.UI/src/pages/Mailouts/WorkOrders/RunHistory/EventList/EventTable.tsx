import { useEffect, useState } from 'react';
import { IWorkOrderEventListItem } from '../../WorkOrderTemplate/interface';
import { useNavigate, useParams } from "react-router-dom";
import { useMailoutStore } from '../../../../../app/stores/mailoutStore';
import {
    createTableColumn,
    TableColumnDefinition,
    TableCellLayout,
    TableCellActions,
    Menu,
    Button,
    MenuTrigger,
    MenuPopover,
    MenuList,
    MenuDivider,
    MenuItem
} from '@fluentui/react-components';
import { compareAsc, format } from 'date-fns';
import { DataGrid } from '../../../../../components/DataGrid';
import DataGridLink from '../../../../../components/DataGrid/Components/DataGridLink';
import { RoutePath } from '../../../routes';
import { observer } from 'mobx-react-lite';
import { MoreHorizontalRegular } from '@fluentui/react-icons';
import { DeleteIcon } from '../../../../../components/icons';
import { getRunType } from '../getRunType';
import RightAlign from '../../../../../components/DataGrid/Components/RightAlign';
import NumberCell from '../../../../../components/DataGrid/Components/NumberCell';
import MoneyCell from '../../../../../components/DataGrid/Components/MoneyCell';
import NaveItemRoute from '../../../../../components/layout/SideNav/Menu/NavItemRoute';
import { getRunHistoryArr } from './utils';

const EventTable = () => {
    const [events, setEvents] = useState<IWorkOrderEventListItem[]>([]);
    const { workOrderStore } = useMailoutStore();
    const { id } = useParams<{ id: string }>();
    const navigate = useNavigate();

    useEffect(() => {
        if (id) {
            const getEvents = async () => {
                const workOrder = await workOrderStore.getWorkOrderById(id);
                setEvents(workOrder?.eventList ?? []);
            };
            getEvents();
        }
    }, [id]);

    const handleDelete = async (eventId: string) => {
        if (id) {
            await workOrderStore.deleteWorkOrderEvent({
                workOrderEventId: eventId,
                workOrderId: id
            });
            navigate(`${RoutePath.WorkOrders}/${id}/event-history`);
        }
    };

    const columns: TableColumnDefinition<IWorkOrderEventListItem>[] = [
        createTableColumn<IWorkOrderEventListItem>({
            columnId: 'TransactionDate',
            compare: (a, b) => {
                return compareAsc(a.transactionDate, b.transactionDate);
            },
            renderHeaderCell: () => {
                return 'Transaction Date';
            },
            renderCell: (item) => {
                return (
                    <TableCellLayout>
                        {format(item.transactionDate, 'MM/dd/YYY h:mm aaa')}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IWorkOrderEventListItem>({
            columnId: 'RunType',
            compare: (a, b) => {
                return a.runType.localeCompare(b.runType);
            },
            renderHeaderCell: () => {
                return 'Run Type';
            },
            renderCell: (item) => {
                return (
                    <TableCellLayout>
                        <DataGridLink to={`${item.id}`}>
                            {getRunType(item.runType)}
                        </DataGridLink>
                        <TableCellActions>
                            <Menu>
                                <MenuTrigger>
                                    <Button
                                        appearance="subtle"
                                        aria-label="more"
                                        icon={<MoreHorizontalRegular />}
                                    />
                                </MenuTrigger>
                                <MenuPopover>
                                    <MenuList>
                                        <NaveItemRoute to={`${item.id}`}>
                                            Mailout Details
                                        </NaveItemRoute>
                                        <NaveItemRoute
                                            to={`${item.id}/subjurisdiction-tax-table`}
                                        >
                                            Subjurisdiction Totals
                                        </NaveItemRoute>
                                        <NaveItemRoute
                                            to={`${item.id}/property-accounts-table`}
                                        >
                                            Property Accounts
                                        </NaveItemRoute>
                                        <MenuDivider />
                                        <MenuItem
                                            onClick={() =>
                                                handleDelete(item.id)
                                            }
                                            icon={<DeleteIcon />}
                                        >
                                            Delete Run
                                        </MenuItem>
                                    </MenuList>
                                </MenuPopover>
                            </Menu>
                        </TableCellActions>
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IWorkOrderEventListItem>({
            columnId: 'DataloadEventName',
            compare: (a, b) => {
                return a.dataloadEventName.localeCompare(b.dataloadEventName);
            },
            renderHeaderCell: () => {
                return 'Data Load';
            },
            renderCell: (item) => {
                return (
                    <TableCellLayout>{item.dataloadEventName}</TableCellLayout>
                );
            }
        }),
        createTableColumn<IWorkOrderEventListItem>({
            columnId: 'EnvelopeCount',
            compare: (a, b) => {
                return a.envelopeCount.localeCompare(b.envelopeCount);
            },
            renderHeaderCell: () => {
                return <RightAlign>Envelope Count</RightAlign>;
            },
            renderCell: (item) => {
                return <NumberCell value={item.envelopeCount} />;
            }
        }),
        createTableColumn<IWorkOrderEventListItem>({
            columnId: 'LetterCount',
            compare: (a, b) => {
                return a.letterCount.localeCompare(b.letterCount);
            },
            renderHeaderCell: () => {
                return <RightAlign>Letter Count</RightAlign>;
            },
            renderCell: (item) => {
                return <NumberCell value={item.letterCount} />
            }
        }),
        createTableColumn<IWorkOrderEventListItem>({
            columnId: 'PropertyCount',
            compare: (a, b) => {
                return a.propertyCount.localeCompare(b.propertyCount);
            },
            renderHeaderCell: () => {
                return <RightAlign>Property Count</RightAlign>;
            },
            renderCell: (item) => {
                return <NumberCell value={item.propertyCount}/>;
            }
        }),
        createTableColumn<IWorkOrderEventListItem>({
            columnId: 'BaseTax',
            compare: (a, b) => {
                return a.totalBaseTax.localeCompare(b.totalBaseTax);
            },
            renderHeaderCell: () => {
                return <RightAlign>Base Tax</RightAlign>;
            },
            renderCell: (item) => {
                return (
                    <MoneyCell value={item.totalBaseTax} />
                );
            }
        }),
        createTableColumn<IWorkOrderEventListItem>({
            columnId: 'TotalTaxDue',
            compare: (a, b) => {
                return a.totalCalculatedTax.localeCompare(b.totalCalculatedTax);
            },
            renderHeaderCell: () => {
                return <RightAlign>Total Tax Due</RightAlign>;
            },
            renderCell: (item) => {
                return (
                    <MoneyCell
                        value={item.totalCalculatedTax}
                    />
                );
            }
        })
    ];
    const columnSizingOptions = {
        TransactionDate: {},
        RunType: {},
        DataloadEventName: {},
        EvenvelopeCount: {},
        LetterCount: {},
        PropertyCount: {},
        BaseTax: {},
        TotalTaxDue: {}
    };

    return (
        <>
            <DataGrid<IWorkOrderEventListItem>
                items={events}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                csv={{ getItemArray: getRunHistoryArr }}
                loading={{ isLoading: workOrderStore.isUpdating }}
            />
        </>
    );
};
export default observer(EventTable);
