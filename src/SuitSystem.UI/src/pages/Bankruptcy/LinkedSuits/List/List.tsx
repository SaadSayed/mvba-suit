import { observer } from 'mobx-react-lite';
import { IDataGridOptions } from '../../interfaces';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import {
    createTableColumn,
    TableCellActions,
    TableCellLayout,
    TableColumnDefinition,
    TableRowId
} from '@fluentui/react-components';
import { IListOptionWithId } from '../../../../app/interfaces/IListOption';
import { DataGrid } from '../../../../components/DataGrid';
import { getItemArr } from './getItemArr';
import ContextButton from '../../../../components/ContextMenu/ContextButton';
import RemoveSuit from './RemoveSuit';
import { useNavigate, useParams } from "react-router-dom";
import { NewButton } from '../../../../components/Toolbar/Components/NewButton';
import { SearchIcon, TextBulletListSearch } from '../../../../components/icons';
import { useState } from 'react';
import PageExternalLink from '../../../../components/layout/SideNav/Menu/PageExternalLink';
import { calculateColumnSizes, createSizingConfig, ColumnSizingConfig } from '../../../../components/DataGrid/ColumnSizing/columnSizing';
import { useStore } from '../../../../app/stores/store';

const List = (props: IDataGridOptions) => {
    const { caseDetailsStore, linkedSuitsStore } = useBankruptcyCaseStore();
    const { layoutStore } = useStore();
    const [selections, setSelections] = useState<TableRowId[]>([]);
    const { id } = useParams<{ id: string }>();
    const navigate = useNavigate();
    const canEdit = id && caseDetailsStore.data.canEdit;
    const columns: TableColumnDefinition<IListOptionWithId>[] = [
        createTableColumn<IListOptionWithId>({
            columnId: 'Case',
            compare: (a, b) => a.value.localeCompare(b.value),
            renderHeaderCell: () => 'Case',
            renderCell: (item) => {
                return (
                    <TableCellLayout>
                        <PageExternalLink href={`/#/suitCase/${item.id}`}>
                            {item.label}
                        </PageExternalLink>
                        {canEdit && (
                            <>
                                <TableCellActions>
                                    <ContextButton
                                        menuList={
                                            <RemoveSuit
                                                bankruptcyId={id}
                                                suitIds={[item.id]}
                                                label={`Remove suit`}
                                            />
                                        }
                                    />
                                </TableCellActions>
                            </>
                        )}
                    </TableCellLayout>
                );
            }
        })
    ];

    const sizingConfig: ColumnSizingConfig = createSizingConfig({
        fixedWidths: {
            Case: 1000
        }
    });
    const columnSizingOptions = calculateColumnSizes(
        layoutStore.gridDimensions.width,
        columns,
        sizingConfig
    );

    const handleNew = () => {
        navigate(`/bankruptcy/${id}/linked-suits/search`);
    };

    return (
        <>
            <DataGrid<IListOptionWithId>
                items={caseDetailsStore.linkedSuits}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                csv={{ getItemArray: getItemArr, fileName: `${caseDetailsStore.getCaseNumber(id as string)}-linked-suits` }}
                toolbar={{
                    action: (
                        canEdit ? (
                            <>
                                <NewButton
                                    icon={<TextBulletListSearch />}
                                    onClick={handleNew}
                                    tooltip="Search suits"
                                />
                                <RemoveSuit
                                    bankruptcyId={id}
                                    suitIds={selections as string[]}
                                    isDisabled={selections.length === 0}
                                    isLoading={linkedSuitsStore.loading}
                                />
                            </>
                        ) : undefined
                    ),
                    hideToolbar: props.hideToolbar,
                }}
                filter={{ hideFilter: props.hideFilter }}
                selection={{ selectionMode: 'multiselect', selections, onSelect: setSelections }}
                loading={{ isLoading: caseDetailsStore.loading || linkedSuitsStore.loading }}
                layout={{ autoResize: props.autoResize }}
            />
        </>
    );
};
export default observer(List);
