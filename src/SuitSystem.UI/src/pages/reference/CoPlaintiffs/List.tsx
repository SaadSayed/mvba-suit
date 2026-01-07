import {
    TableCellActions,
    TableCellLayout,
    TableColumnDefinition,
    TableRowId,
    createTableColumn
} from '@fluentui/react-components';
import { observer } from 'mobx-react-lite';
import { useState } from 'react';
import {
    ICoPlaintiff,
    ICoPlaintiffListItem
} from '../../../app/interfaces/ICoPlaintiff';
import { CoPlaintiffRoutePath } from './routes';
import DataGridLink from '../../../components/DataGrid/Components/DataGridLink';
import {
    constructContactName,
    getCoPlaintiffItemArr
} from './getCoPlaintiffItemArr';
import Card from './View/Card';
import { DataGrid } from '../../../components/DataGrid';
import { calculateColumnSizes, createSizingConfig, ColumnSizingConfig } from '../../../components/DataGrid/ColumnSizing/columnSizing';
import { useStore } from '../../../app/stores/store';
import ContextButton from '../../../components/ContextMenu/ContextButton';
import ActionList from './ActionList';
import { CommonListActionRow } from '../../../components/FormPage/common/CommonListActionRow';
import { useSuitReferenceStore } from '../../../app/stores/suitReferenceStore/store';

const List = () => {
    const [selections, setSelections] = useState<TableRowId[]>([]);
    const { coPlaintiffStore } = useSuitReferenceStore();
    const { layoutStore } = useStore();

    const coPlaintiffs = coPlaintiffStore.coPlaintiffList;

    const columns: TableColumnDefinition<
        ICoPlaintiffListItem | ICoPlaintiff
    >[] = [
        createTableColumn<ICoPlaintiffListItem>({
            columnId: 'Name',
            compare: (a, b) => a.name.localeCompare(b.name),
            renderHeaderCell: () => 'Name',
            renderCell: (coPlaintiff) => {
                return (
                    <TableCellLayout>
                        <DataGridLink
                            to={`${CoPlaintiffRoutePath.ListCoPlaintiffs}/${coPlaintiff.id}`}
                        >
                            {coPlaintiff.name}
                        </DataGridLink>
                        <TableCellActions>
                            <ContextButton
                                menuList={
                                    <ActionList coPlaintiff={coPlaintiff} />
                                }
                            />
                        </TableCellActions>
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<ICoPlaintiffListItem>({
            columnId: 'Type',
            compare: (a, b) =>
                `${a.coPlaintiffType}`.localeCompare(`${b.coPlaintiffType}`),
            renderHeaderCell: () => 'Type',
            renderCell: (coPlaintiff) => {
                const type = coPlaintiff.coPlaintiffType?.label ?? '';
                return type;
            }
        }),
        createTableColumn<ICoPlaintiffListItem>({
            columnId: 'ContactName',
            compare: (a, b) =>
                `${a.contactPersonName}`.localeCompare(
                    `${b.contactPersonName}`
                ),
            renderHeaderCell: () => 'Contact Name',
            renderCell: (coPlaintiff) => {
                const contactName = constructContactName(coPlaintiff);
                return contactName;
            }
        }),
        createTableColumn<ICoPlaintiffListItem>({
            columnId: 'Address',
            renderHeaderCell: () => {
                return 'Address';
            },
            renderCell: (coPlaintiff) => {
                return coPlaintiff.address.singleLineAddress;
            }
        })
    ];
    const sizingConfig: ColumnSizingConfig<string> = createSizingConfig({
        fixedWidths: {
            Name: 250,
            Type: 150,
            ContactName: 200,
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
        coPlaintiff: ICoPlaintiffListItem,
        onSelect: (id: string) => void,
        isSelected: boolean
    ) => {
        return (
            <Card
                coPlaintiff={coPlaintiff}
                onSelect={onSelect}
                isSelected={isSelected}
            />
        );
    };

    return (
        <>
            <DataGrid<ICoPlaintiffListItem>
                items={coPlaintiffs}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                layout={{ title: 'Co-Plaintiff List' }}
                csv={{ getItemArray: getCoPlaintiffItemArr }}
                toolbar={{
                    action: (
                        <CommonListActionRow
                            selections={selections}
                            editPermissions={true}
                            onDelete={coPlaintiffStore.deleteMultipleCoPlaintiffs}
                            onDownload={coPlaintiffStore.downloadLabels}
                            isDownloading={coPlaintiffStore.isDownloadingLabels}
                            name="Co-Plaintiffs"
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
