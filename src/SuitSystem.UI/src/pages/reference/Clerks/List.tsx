import { observer } from 'mobx-react-lite';
import { useStore } from '../../../app/stores/store';
import { IClerk } from '../../../app/interfaces/IClerk';

import { createClerkTitle, getClerkItemArr } from './utils';
import { formatAddressAsString } from '../../../app/utilities/address/formatAddressAsString';
import { ClerkRoutePath } from './routes';
import DataGridLink from '../../../components/DataGrid/Components/DataGridLink';
import { useState } from 'react';
import DownloadButton from './Edit/DownloadButton';
import { DeleteButton } from '../../../components/Toolbar/Components/DeleteButton';
import {
    TableRowId,
    TableColumnDefinition,
    createTableColumn,
    TableCellLayout,
    TableCellActions
} from '@fluentui/react-components';
import ViewCard from './View/ViewCard';
import { DataGrid } from '../../../components/DataGrid';
import { calculateColumnSizes, createSizingConfig, ColumnSizingConfig } from '../../../components/DataGrid/ColumnSizing/columnSizing';
import { userHasReferencePageEditPermission } from '../userPermissions';
import ContextButton from '../../../components/ContextMenu/ContextButton';
import ActionList from './View/ActionList';
import { useSuitReferenceStore } from '../../../app/stores/suitReferenceStore/store';
import { CommonListActionRow } from '../../../components/FormPage/common/CommonListActionRow';

const List = () => {
    const [selections, setSelections] = useState<TableRowId[]>([]);
    const { layoutStore, userStore } = useStore();
    const { clerkStore } = useSuitReferenceStore();
    const clerks: IClerk[] = clerkStore.clerkList;
    const editPermissions = userHasReferencePageEditPermission(
        userStore.effectivePermissions
    );

    const columns: TableColumnDefinition<IClerk>[] = [
        createTableColumn<IClerk>({
            columnId: 'Title',
            compare: (a, b) => {
                return a.name.localeCompare(b.name);
            },
            renderHeaderCell: () => {
                return 'Title';
            },
            renderCell: (clerk) => {
                const clerkTitle = createClerkTitle(clerk);
                return (
                    <TableCellLayout>
                        <DataGridLink
                            to={`${ClerkRoutePath.Clerks}/${clerk.id}`}
                        >
                            {clerkTitle}
                        </DataGridLink>
                        <TableCellActions>
                            <ContextButton
                                menuList={<ActionList clerk={clerk} />}
                            />
                        </TableCellActions>
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IClerk>({
            columnId: 'Name',
            compare: (a, b) => {
                return a.name.localeCompare(b.name);
            },
            renderHeaderCell: () => {
                return 'Name';
            },
            renderCell: (clerk) => {
                return clerk.name;
            }
        }),
        createTableColumn<IClerk>({
            columnId: 'Address',
            renderHeaderCell: () => {
                return 'Address';
            },
            renderCell: (clerk) => {
                return formatAddressAsString(clerk.address);
            }
        }),
        createTableColumn<IClerk>({
            columnId: 'Phone',
            renderHeaderCell: () => {
                return 'Phone';
            },
            renderCell: (clerk) => {
                return clerk.phone.formattedNumber;
            }
        }),
        createTableColumn<IClerk>({
            columnId: 'Fax',
            renderHeaderCell: () => {
                return 'Fax';
            },
            renderCell: (clerk) => {
                return clerk.fax.formattedNumber;
            }
        })
    ];

    const sizingConfig: ColumnSizingConfig<string> = createSizingConfig({
        fixedWidths: {
            Title: 250,
            Name: 150,
            Phone: 150,
            Fax: 150,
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
        clerk: IClerk,
        onSelect: (id: string) => void,
        isSelected: boolean
    ) => {
        return (
            <ViewCard
                clerk={clerk}
                onSelect={onSelect}
                isSelected={isSelected}
            />
        );
    };

    return (
        <>
            <DataGrid<IClerk>
                items={clerks}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                view={{ card: createCard }}
                csv={{ getItemArray: getClerkItemArr }}
                toolbar={{
                    action: (
                        <CommonListActionRow
                            selections={selections}
                            editPermissions={editPermissions}
                            onDelete={clerkStore.deleteMultipleClerks}
                            isDownloading={clerkStore.isDownloadingLabels}
                            name="clerks"
                            onDownload={clerkStore.downloadLabels}
                            includeNewButton
                        />
                    ),
                }}
                selection={{ selectionMode: 'multiselect', selections, onSelect: setSelections }}
                loading={{ isLoading: clerkStore.loading }}
            />
        </>
    );
};
export default observer(List);
