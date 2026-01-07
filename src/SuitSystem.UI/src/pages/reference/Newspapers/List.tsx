import {
    TableCellActions,
    TableCellLayout,
    TableColumnDefinition,
    TableRowId,
    createTableColumn
} from '@fluentui/react-components';
import { observer } from 'mobx-react-lite';
import { useState } from 'react';
import { useStore } from '../../../app/stores/store';
import { INewspaper } from './INewspaper';
import { getNewspaperItemArr } from './utils';
import DataGridLink from '../../../components/DataGrid/Components/DataGridLink';
import { NewspaperRoutePath } from './routes';
import Card from './View/Card';
import { DataGrid } from '../../../components/DataGrid';
import { calculateColumnSizes, createSizingConfig, ColumnSizingConfig } from '../../../components/DataGrid/ColumnSizing/columnSizing';
import { userHasReferencePageEditPermission } from '../userPermissions';
import ContextButton from '../../../components/ContextMenu/ContextButton';
import ActionList from './ActionList';
import { CommonListActionRow } from '../../../components/FormPage/common/CommonListActionRow';
import { useSuitReferenceStore } from '../../../app/stores/suitReferenceStore/store';

const List = () => {
    const [selections, setSelections] = useState<TableRowId[]>([]);
    const { userStore, layoutStore } = useStore();
    const { newspaperStore } = useSuitReferenceStore();
    const newspaperList = newspaperStore.newspaperList;
    const permission = userHasReferencePageEditPermission(
        userStore.effectivePermissions
    );

    const columns: TableColumnDefinition<INewspaper>[] = [
        createTableColumn<INewspaper>({
            columnId: 'Name',
            compare: (a, b) => {
                return a.name.localeCompare(b.name);
            },
            renderHeaderCell: () => {
                return 'Name';
            },
            renderCell: (newspaper) => {
                return (
                    <TableCellLayout>
                        <DataGridLink
                            to={`${NewspaperRoutePath.ListNewspapers}/${newspaper.id}`}
                        >
                            {newspaper.county?.label} - {newspaper.name}
                        </DataGridLink>
                        <TableCellActions>
                            <ContextButton
                                menuList={<ActionList newspaper={newspaper} />}
                            />
                        </TableCellActions>
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<INewspaper>({
            columnId: 'PublicationDay',
            compare: (a, b) => {
                return a.publicationDay && b.publicationDay
                    ? a.publicationDay.localeCompare(b?.publicationDay)
                    : 0;
            },
            renderHeaderCell: () => {
                return 'Publication Day';
            },
            renderCell: (newspaper) => {
                return newspaper.publicationDay;
            }
        }),
        createTableColumn<INewspaper>({
            columnId: 'Address',
            compare: (a, b) => {
                return a.address.singleLineAddress.localeCompare(
                    b.address.singleLineAddress
                );
            },
            renderHeaderCell: () => {
                return 'Address';
            },
            renderCell: (newspaper) => {
                return newspaper.address.singleLineAddress;
            }
        }),
        createTableColumn<INewspaper>({
            columnId: 'Phone',
            compare: (a, b) => {
                return a.phone.formattedNumber.localeCompare(
                    b.phone.formattedNumber
                );
            },
            renderHeaderCell: () => {
                return 'Phone';
            },
            renderCell: (newspaper) => {
                return newspaper.phone.formattedNumber;
            }
        })
    ];
    const sizingConfig: ColumnSizingConfig<string> = createSizingConfig({
        fixedWidths: {
            Name: 300,
            PublicationDay: 200,
            Phone: 200,
        },
        flexWeights: {
            Address: 1.0,
        },
    });

    const columnSizingOptions = calculateColumnSizes(
        layoutStore.gridDimensions.width,
        columns,
        sizingConfig
    );

    const createCard = (
        newspaper: INewspaper,
        onSelect: (id: string) => void,
        isSelected: boolean
    ) => {
        return (
            <>
                <Card
                    newspaper={newspaper}
                    onSelect={onSelect}
                    isSelected={isSelected}
                    truncate
                    truncateLength={45}
                />
            </>
        );
    };

    return (
        <>
            <DataGrid<INewspaper>
                items={newspaperList}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                csv={{ getItemArray: getNewspaperItemArr }}
                toolbar={{
                    action: (
                        <CommonListActionRow
                            selections={selections}
                            editPermissions={permission}
                            onDelete={newspaperStore.deleteMultipleNewspapers}
                            onDownload={newspaperStore.downloadPrintLabels}
                            isDownloading={newspaperStore.isDownloadingLabels}
                            name="newspapers"
                            includeNewButton
                        />
                    )
                }}
                view={{ card: createCard }}
                selection={{ selectionMode: 'multiselect', onSelect: setSelections, selections }}
            />
        </>
    );
};
export default observer(List);
