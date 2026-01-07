import {
    createTableColumn,
    TableCellActions,
    TableCellLayout,
    TableColumnDefinition
} from '@fluentui/react-components';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import {
    BankruptcyCaseEventFilterType,
    BankruptcyCaseEventType,
    IBankruptcyCaseHistory
} from '../interface';
import { useLocation, useParams } from "react-router-dom";
import ContextButton from '../../../../components/ContextMenu/ContextButton';
import { Date } from '../../../../components/typography/Date';
import { DataGrid } from '../../../../components/DataGrid';
import { observer } from 'mobx-react-lite';
import NavItemRoute from '../../../../components/layout/SideNav/Menu/NavItemRoute';
import { getHistoryArr } from './getHistoryArr';
import { DeleteButton } from '../../../../components/Toolbar/Components/DeleteButton';
import NewLinkButton from '../../../../components/buttons/NewLinkButton';
import { DataGridTextArea } from '../../../../components/DataGrid/Components/DataGridTextArea';
import EventCategoryIcon, {
    FILTER_EVENT_CATEGORY_LIST
} from './EventCategoryIcon';
import { useStore } from '../../../../app/stores/store';
import Filter from '../../../../components/DataGrid/Components/ColumnHeaders/Filter';
import { DEFAULT_FILTER } from '../../../../app/stores/bankruptcyCase/history';
import ReactMarkdown from 'react-markdown';
import { calculateColumnSizes, createSizingConfig, ColumnSizingConfig } from '../../../../components/DataGrid/ColumnSizing/columnSizing';

const List = () => {
    const { id } = useParams<{ id: string }>();
    const { layoutStore } = useStore();
    const { bankruptcyCaseHistoryStore, caseDetailsStore } =
        useBankruptcyCaseStore();
    const { userStore } = useStore();
    const location = useLocation();
    const newRoute = location.pathname + '/new';
    const history = bankruptcyCaseHistoryStore.historyList;
    const editPermissions = bankruptcyCaseHistoryStore.data.canEdit;

    function userCanEditComment(history: IBankruptcyCaseHistory) {
        return (
            history.user.value === userStore.userSettings?.loginName ||
            userStore.effectiveUserPermissions.canChangeOthersComments
        );
    }

    const columns: TableColumnDefinition<IBankruptcyCaseHistory>[] = [
        createTableColumn<IBankruptcyCaseHistory>({
            columnId: 'Event',
            renderHeaderCell: () => {
                return (
                    <>
                        {' '}
                        <Filter
                            list={FILTER_EVENT_CATEGORY_LIST}
                            onFilterChange={(selectedItems) => {
                                bankruptcyCaseHistoryStore.setCategoryFilter(
                                    selectedItems as BankruptcyCaseEventFilterType[]
                                );
                            }}
                            setSortBy={bankruptcyCaseHistoryStore.setSortBy}
                            defaultSelections={
                                DEFAULT_FILTER
                            }
                        />
                    </>
                );
            },
            renderCell: (history) => {
                return (<TableCellLayout>
                <EventCategoryIcon
                                eventCategory={history.eventCategory}
                            />
                        
                
                       

                        {history.eventCategory.value ===
                            BankruptcyCaseEventType.Comment &&
                            userCanEditComment(history) && (
                                <>
                                    <TableCellActions>
                                        <ContextButton
                                            menuList={
                                                <>
                                                    <NavItemRoute
                                                        to={`/bankruptcy/${id}/history/${history.id}`}
                                                    >
                                                        Edit
                                                    </NavItemRoute>
                                                    <DeleteButton
                                                        onClick={async () => {
                                                            bankruptcyCaseHistoryStore.deleteComment(
                                                                {
                                                                    ids: [
                                                                        history.id
                                                                    ]
                                                                }
                                                            );
                                                        }}
                                                        type="menu"
                                                    />
                                                </>
                                            }
                                        />
                                    </TableCellActions>
                                </>
                            )}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyCaseHistory>({
            columnId: 'Description',
            // Sorting by description is not currently implemented with the filter.
            renderHeaderCell: () => 'Description',
            renderCell: (history) => {
                return (
                    <TableCellLayout>
                        <DataGridTextArea text={history.eventDescription} />
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyCaseHistory>({
            columnId: 'EventDate',
            // Sorting by event date is not currently implemented with the filter.
            renderHeaderCell: () => 'Event Date',
            renderCell: (history) => {
                return (
                    <TableCellLayout>
                        <Date date={history.eventDate} />
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyCaseHistory>({
            columnId: 'CreateDate',
            // Sorting by create date is not currently implemented with the filter.
            renderHeaderCell: () => 'Create Date',
            renderCell: (history) => {
                return (
                    <TableCellLayout>
                        <Date date={history.createDate} />
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyCaseHistory>({
            columnId: 'CreatedBy',
            // Sorting by created by is not currently implemented with the filter.
            renderHeaderCell: () => 'Created By',
            renderCell: (history) => {
                return <TableCellLayout>{history.user.label}</TableCellLayout>;
            }
        })
    ];
    const sizingConfig: ColumnSizingConfig = createSizingConfig({
        fixedWidths: {
            Event: 50,
            EventDate: 160,
            CreateDate: 160,
        },
        flexWeights: {
            Description: 1.0,
        },
        reserved: 48,
    });

    const columnSizingOptions = calculateColumnSizes(
        layoutStore.gridDimensions.width,
        columns,
        sizingConfig
    );

    return (
        <DataGrid<IBankruptcyCaseHistory>
            items={history}
            columns={columns}
            columnSizingOptions={columnSizingOptions}
            csv={{ getItemArray: getHistoryArr, fileName: `${caseDetailsStore.getCaseNumber(id as string)}-case-history` }}
            toolbar={{
                action:
                    editPermissions ? (
                        <NewLinkButton tooltip="Add Comment" to={newRoute} />
                    ) : (
                        <></>
                    ),
            }}
            loading={{ isLoading: bankruptcyCaseHistoryStore.loading }}
        />
    );
};
export default observer(List);
