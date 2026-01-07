import { observer } from 'mobx-react-lite';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import {
    Badge,
    createTableColumn,
    MenuItem,
    SkeletonItem,
    Spinner,
    TableCellActions,
    TableCellLayout,
    TableColumnDefinition,
    TableRowId
} from '@fluentui/react-components';
import { IBankruptcyTract } from '../interfaces';
import { useState } from 'react';
import TractCard from './View/TractCard';
import { DataGrid } from '../../../../components/DataGrid';
import { CommonListActionRow } from '../../../../components/FormPage/common/CommonListActionRow';
import { getItemArr } from './getItemArr';
import PageItemRoute from '../../../../components/layout/SideNav/Menu/PageItemRoute';
import { IDataGridOptions } from '../../interfaces';
import ControlledContextButton from '../../../../components/ContextMenu/ControlledContextButton';
import { PrioritySort } from '../../../../components/ContextMenu/PrioritySort';
import { DeleteButton } from '../../../../components/Toolbar/Components/DeleteButton';
import { StatusIcon } from '../../../../components/icons';
import { useToggleActiveStyles } from '../../../Mailouts/LetterTemplates/LetterTemplate/ActionBar';
import Merge from './Merge';
import TractPrioritySort from './TractPrioritySort';
import ActiveInactiveSelector from '../../../../components/DataGrid/ActiveInactiveSelector';
import AlertPanel from '../../../../components/layout/Comment/AlertPanel';
import { ICommentConfig } from '../../../../components/layout/SideNav/PageWithPanelScroll';
import { printListOptions } from '../../../../app/utilities/listOption/printListOptions';
import { formatDate } from '../../../../app/utilities/date/formatDate';
import RightAlign from '../../../../components/DataGrid/Components/RightAlign';
import MoneyCell from '../../../../components/DataGrid/Components/MoneyCell';
import NewTractsButton from './NewTractsButton';
import UpdateTaxes from './UpdateTaxes';
import { useParams } from 'react-router-dom';
import { useStore } from '../../../../app/stores/store';
import {
    calculateColumnSizes,
    createSizingConfig,
    ColumnSizingConfig
} from '../../../../components/DataGrid/ColumnSizing/columnSizing';

interface IOwnProps extends IDataGridOptions {
    tractList?: IBankruptcyTract[];
}

const List = (props: IOwnProps) => {
    const { tractStore, caseDetailsStore } = useBankruptcyCaseStore();
    const { userStore, layoutStore } = useStore();
    const isAdmin = userStore.effectiveUserPermissions?.isAdmin;
    const { id } = useParams<{ id: string }>();
    const [selections, setSelections] = useState<TableRowId[]>([]);
    const [listType, setListType] = useState<'active' | 'inactive' | 'both'>(
        'active'
    );

    // Determine which list to display based on props and listType state
    const tractList = props.tractList
        ? props.tractList
        : listType === 'active'
          ? tractStore.activeTractList
          : listType === 'inactive'
            ? tractStore.inactiveTractList
            : [...tractStore.activeTractList, ...tractStore.inactiveTractList];

    const editPermissions = tractStore.data.canEdit;
    const styles = useToggleActiveStyles();
    const ACTIVE = 'Deactivate tract';
    const INACTIVE = 'Activate tract';

    const columns: TableColumnDefinition<IBankruptcyTract>[] = [
        createTableColumn<IBankruptcyTract>({
            columnId: 'TractNumber',
            compare: (a, b) =>
                parseFloat(a.displayOrderNumber) -
                parseFloat(b.displayOrderNumber),
            renderHeaderCell: () => 'Tract #',
            renderCell: (tract) => {
                return (
                    <TableCellLayout>
                        {tractStore.isUpdatingSortOrder ? (
                            <SkeletonItem size={16} shape="square" />
                        ) : (
                            tract.displayOrderNumber
                        )}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyTract>({
            columnId: 'Jurisdiction',
            compare: (a, b) =>
                printListOptions(a.jurisdictions).localeCompare(
                    printListOptions(b.jurisdictions)
                ),
            renderHeaderCell: () => 'Jurisdiction',
            renderCell: (tract) => {
                return (
                    <TableCellLayout>
                        {printListOptions(tract.jurisdictions)}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyTract>({
            columnId: 'AccountNumber',
            compare: (a, b) => a.accountNumber.localeCompare(b.accountNumber),
            renderHeaderCell: () => 'Account Number',
            renderCell: (tract) => {
                const [open, setOpen] = useState(false);
                const [updating, setUpdating] = useState(false);

                const handleStatusChange = async () => {
                    setUpdating(true);
                    await tractStore.toggleIsActive(tract.id);
                    setUpdating(false);
                };

                return (
                    <TableCellLayout truncate>
                        <div
                            style={{
                                display: 'flex'
                            }}
                        >
                            <PageItemRoute
                                to={`/bankruptcy/${tract.bankruptcyCaseId}/tracts/${tract.id}`}
                            >
                                {tract.accountNumber}
                            </PageItemRoute>{' '}
                            {!tract.isActive && (
                                <div
                                    style={{
                                        marginLeft: '6px',
                                        marginTop: '6px'
                                    }}
                                >
                                    <Badge color="danger">Inactive</Badge>
                                </div>
                            )}
                        </div>

                        <TableCellActions>
                            {tractStore.data.canEdit && (
                                <ControlledContextButton
                                    open={open}
                                    setOpen={setOpen}
                                    menuList={
                                        <>
                                            <>
                                                <DeleteButton
                                                    onClick={() =>
                                                        tractStore.deleteTract({
                                                            ids: [tract.id]
                                                        })
                                                    }
                                                    tooltip={
                                                        tract.hasClaims
                                                            ? 'Cannot delete tract with claims'
                                                            : undefined
                                                    }
                                                    disabled={
                                                        !isAdmin &&
                                                        tract.hasClaims
                                                    }
                                                    type="menu"
                                                    subtitle={`Are you sure you want to delete account ${tract?.accountNumber}?`}
                                                />
                                                <MenuItem
                                                    icon={
                                                        updating ? (
                                                            <Spinner />
                                                        ) : (
                                                            <StatusIcon />
                                                        )
                                                    }
                                                    onClick={handleStatusChange}
                                                    className={
                                                        tract.isActive
                                                            ? styles.inactive
                                                            : styles.active
                                                    }
                                                    disabled={updating}
                                                >
                                                    {tract.isActive
                                                        ? ACTIVE
                                                        : INACTIVE}
                                                </MenuItem>
                                                <PrioritySort
                                                    sortNumber={parseInt(
                                                        tract.displayOrderNumber
                                                    )}
                                                    setOpen={setOpen}
                                                    setSortOrder={
                                                        tractStore.setSortOrder
                                                    }
                                                />
                                            </>
                                        </>
                                    }
                                />
                            )}
                        </TableCellActions>
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyTract>({
            columnId: 'Status',
            compare: (a, b) =>
                `${a.isActive ? 'Active' : 'Inactive'}`.localeCompare(
                    `${b.isActive ? 'Active' : 'Inactive'}`
                ),
            renderHeaderCell: () => 'Status',
            renderCell: (tract) => {
                return (
                    <TableCellLayout truncate>
                        {tract.isActive ? 'Active' : 'Inactive'}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyTract>({
            columnId: 'AssessedName',
            compare: (a, b) => a.assessedName.localeCompare(b.assessedName),
            renderHeaderCell: () => 'Assessed Name',
            renderCell: (tract) => {
                return (
                    <TableCellLayout truncate>
                        {tract.assessedName}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyTract>({
            columnId: 'PropertyDescription',
            compare: (a, b) =>
                a.propertyType.label.localeCompare(b.propertyType.label),
            renderHeaderCell: () => 'Property Description',
            renderCell: (tract) => {
                return (
                    <TableCellLayout truncate>
                        {tract.propertyDescription}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyTract>({
            columnId: 'Situs',
            compare: (a, b) =>
                a.situsAddress.singleLineAddress.localeCompare(
                    b.situsAddress.singleLineAddress
                ),
            renderHeaderCell: () => 'Situs',
            renderCell: (tract) => {
                return (
                    <TableCellLayout truncate>
                        {tract.situsAddress.singleLineAddress}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyTract>({
            columnId: 'BaseTax',
            compare: (a, b) => parseFloat(a.baseTax) - parseFloat(b.baseTax),
            renderHeaderCell: () => <RightAlign>Base Tax</RightAlign>,
            renderCell: (tract) => {
                return <MoneyCell value={tract.baseTax} />;
            }
        }),
        createTableColumn<IBankruptcyTract>({
            columnId: 'TotalDue',
            compare: (a, b) => parseFloat(a.totalTax) - parseFloat(b.totalTax),
            renderHeaderCell: () => <RightAlign>Total Due</RightAlign>,
            renderCell: (tract) => {
                return <MoneyCell value={tract.totalTax} />;
            }
        }),
        createTableColumn<IBankruptcyTract>({
            columnId: 'LastClaim',
            compare: (a, b) =>
                new Date(a.dateOfLastClaim ?? 0).getTime() -
                new Date(b.dateOfLastClaim ?? 0).getTime(),
            renderHeaderCell: () => 'Last Claim',
            renderCell: (tract) => {
                return (
                    <TableCellLayout truncate>
                        {formatDate(tract.dateOfLastClaim ?? '')}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyTract>({
            columnId: 'Alert',
            renderHeaderCell: () => 'Tract Alert',
            renderCell: (tract) => {
                const commentConfig: ICommentConfig = {
                    path: `/bankruptcy/${tract.bankruptcyCaseId}/tracts/${tract.id}`,
                    noTextFormatting: true
                };
                return (
                    <TableCellLayout truncate>
                        <AlertPanel
                            commentConfig={commentConfig}
                            maxComments={1}
                        />
                    </TableCellLayout>
                );
            }
        })
    ];

    const createCard = (
        tract: IBankruptcyTract,
        onSelect?: (id: string) => void,
        isSelected?: boolean
    ) => {
        if (props.hideMultiSelect) {
            return <TractCard tract={tract} />;
        }
        return (
            <TractCard
                isUpdatingSortOrder={tractStore.isUpdatingSortOrder}
                tract={tract}
                isSelected={isSelected}
                onSelect={onSelect}
            />
        );
    };

    const sizingConfig: ColumnSizingConfig =
        createSizingConfig({
            fixedWidths: {
                TractNumber: 80,
                Jurisdiction: 200,
                AccountNumber: 150,
                Situs: 200,
                AssessedName: 200,
                PropertyDescription: 250,
                Alert: 300
            },
            reserved: 200,
            minFlexWidth: 80
        });

    const columnSizingOptions = calculateColumnSizes(
        layoutStore.gridDimensions.width,
        columns,
        sizingConfig
    );

    const columnConfig = {
        disableIds: ['AccountNumber'],
        hideIds: ['Status', 'BaseTax', 'TotalDue', 'LastClaim']
    };

    const toggleLst = (type: 'active' | 'inactive' | 'both') => {
        setListType(type);
        setSelections([]);
    };

    return (
        <>
            <DataGrid<IBankruptcyTract>
                items={tractList}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                columnsConfig={columnConfig}
                view={{
                    card: createCard,
                    gridView: tractStore.gridView,
                    setGridView: tractStore.setGridView
                }}
                csv={{
                    getItemArray: getItemArr,
                    headers: [
                        'Tract Number',
                        'Jurisdiction',
                        'Account Number',
                        'Status',
                        'Assessed Name',
                        'Property Description',
                        'Situs',
                        'Base Tax',
                        'Total Due',
                        'Last Claim'
                    ],
                    fileName: `${caseDetailsStore.getCaseNumber(id as string)}-tracts`
                }}
                toolbar={{
                    action: (
                        <CommonListActionRow
                            selections={selections}
                            editPermissions={editPermissions}
                            onDelete={
                                isAdmin ? tractStore.deleteTract : undefined
                            }
                            name="bankruptcy tract"
                            action={
                                editPermissions ? (
                                    <>
                                        <NewTractsButton />
                                        <Merge selections={selections} />
                                        <TractPrioritySort />
                                        <UpdateTaxes />
                                    </>
                                ) : undefined
                            }
                        />
                    ),
                    secondaryAction: (
                        <ActiveInactiveSelector
                            listType={listType}
                            toggleList={toggleLst}
                            activeText="Show Active Tracts"
                            inactiveText="Show Inactive"
                            isDisabled={
                                tractStore.inactiveTractList.length === 0 &&
                                listType === 'active'
                            }
                        />
                    ),
                    hideToolbar: props.hideToolbar
                }}
                filter={{ hideFilter: props.hideFilter }}
                selection={{
                    selectionMode: props.hideMultiSelect
                        ? undefined
                        : 'multiselect',
                    selections,
                    onSelect: props.hideMultiSelect ? undefined : setSelections
                }}
                loading={{ isLoading: tractStore.loading }}
                layout={{ autoResize: props.autoResize }}
            />
        </>
    );
};
export default observer(List);
