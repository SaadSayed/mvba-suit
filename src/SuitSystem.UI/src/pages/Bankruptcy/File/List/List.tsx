import {
    Button,
    createTableColumn,
    MenuButton,
    TableCellActions,
    TableCellLayout,
    TableColumnDefinition,
    TableRowId,
    Text,
    Tooltip
} from '@fluentui/react-components';
import { observer } from 'mobx-react-lite';
import { useState } from 'react';
import { useParams } from "react-router-dom";
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import ContextButton from '../../../../components/ContextMenu/ContextButton';
import { DataGrid } from '../../../../components/DataGrid';
import FI from '../../../../components/Form/FileUpload/FileIcon';
import { DeleteButton } from '../../../../components/Toolbar/Components/DeleteButton';
import { DownloadIcon, EditIcon } from '../../../../components/icons';
import { default as NavItemRoute } from '../../../../components/layout/SideNav/Menu/NavItemRoute';
import { CommonListActionRow } from '../../../../components/FormPage/common/CommonListActionRow';
import { IDataGridOptions } from '../../interfaces';
import { IBankruptcyFile } from '../interfaces';
import { getItemArr } from './getItemArr';
import MenuLink from '../../../../components/layout/SideNav/Menu/MenuLink';
import MenuAction from '../../../../components/layout/SideNav/Menu/MenuAction';
import { useStore } from '../../../../app/stores/store';
import { calculateColumnSizes, createSizingConfig, ColumnSizingConfig } from '../../../../components/DataGrid/ColumnSizing/columnSizing';
import { formatDate } from '../../../../app/utilities/date/formatDate';

const List = ({
    autoResize = false,
    hideFilter = false,
    hideMultiSelect = false,
    hideToolbar = false
}: IDataGridOptions) => {
    const { id } = useParams<{ id: string }>();
    const [selections, setSelections] = useState<TableRowId[]>([]);
    const { fileStore, caseDetailsStore } = useBankruptcyCaseStore();
    const { userStore, layoutStore } = useStore();
    const files = fileStore.fileList;
    const editPermissions = fileStore.data.canEdit;
    const canDeleteFiles =
        userStore.effectiveUserPermissions.canDeleteUploadedFiles;

    const columns: TableColumnDefinition<IBankruptcyFile>[] = [
        createTableColumn<IBankruptcyFile>({
            columnId: 'Description',
            compare: (a, b) =>
                a.fileDescription.localeCompare(b.fileDescription),
            renderHeaderCell: () => 'Description',
            renderCell: (file) => {
                return (
                    <TableCellLayout
                        media={<FI file={new File(['file'], file.name)} />}
                        truncate
                    >
                        <Text>{file.fileDescription}</Text>
                        <TableCellActions>
                            <Tooltip
                                content="Download file"
                                relationship="label"
                            >
                                <Button
                                    appearance="subtle"
                                    icon={<DownloadIcon />}
                                    onClick={() =>
                                        fileStore.downloadFile(file.id)
                                    }
                                    data-testid="download-file-button"
                                />
                            </Tooltip>
                            {editPermissions && (
                                <ContextButton
                                    menuList={
                                        <>
                                            <MenuLink
                                                icon={<EditIcon />}
                                                to={`/bankruptcy/${id}/files/${file.id}`}
                                            >
                                                Edit file details
                                            </MenuLink>
                                            <MenuAction
                                                icon={<DownloadIcon />}
                                                onClick={() =>
                                                    fileStore.downloadFile(
                                                        file.id
                                                    )
                                                }
                                            >
                                                Download file
                                            </MenuAction>
                                            {canDeleteFiles && (
                                                <>
                                                    <DeleteButton
                                                        onClick={() =>
                                                            fileStore.deleteFile(
                                                                {
                                                                    ids: [
                                                                        file.id
                                                                    ]
                                                                }
                                                            )
                                                        }
                                                        type="menu"
                                                        subtitle={`Are you sure you want to delete file ${file?.fileDescription}?`}
                                                    />
                                                </>
                                            )}
                                        </>
                                    }
                                />
                            )}
                        </TableCellActions>
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyFile>({
            columnId: 'FileType',
            compare: (a, b) => a.fileType.label.localeCompare(b.fileType.label),
            renderHeaderCell: () => 'File Type',
            renderCell: (file) => file.fileType.label
        }),
        createTableColumn<IBankruptcyFile>({
            columnId: 'LastUpdatedBy',
            compare: (a, b) =>
                a.lastUpdatedBy.label.localeCompare(b.lastUpdatedBy.label),
            renderHeaderCell: () => 'Last Updated By',
            renderCell: (file) => file.lastUpdatedBy.label
        }),
        createTableColumn<IBankruptcyFile>({
            columnId: 'LastUpdatedOn',
            renderHeaderCell: () => 'Last Updated On',
            renderCell: (file) =>
                formatDate(file.lastUpdatedAt, 'MM/dd/yyyy hh:mm a')
        })
    ];

    const sizingConfig: ColumnSizingConfig = createSizingConfig({
        fixedWidths: {
            Description: 300,
            FileType: 150,
            LastUpdatedBy: 150,
            LastUpdatedOn: 150,
        }
    });
    const columnSizingOptions = calculateColumnSizes(
        layoutStore.gridDimensions.width,
        columns,
        sizingConfig
    );

    return (
        <DataGrid<IBankruptcyFile>
            items={files}
            columns={columns}
            columnSizingOptions={columnSizingOptions}
            csv={{ getItemArray: getItemArr, fileName: `${caseDetailsStore.getCaseNumber(id as string)}-files` }}
            toolbar={{
                action: (
                    <CommonListActionRow
                        selections={selections}
                        editPermissions={editPermissions}
                        onDelete={canDeleteFiles ? fileStore.deleteFile : undefined}
                        name="file(s)"
                        newButtonText="Upload File"
                        includeNewButton
                    />
                ),
                hideToolbar,
            }}
            filter={{ hideFilter }}
            selection={{ selectionMode: hideMultiSelect ? undefined : 'multiselect', selections, onSelect: hideMultiSelect ? undefined : setSelections }}
            loading={{ isLoading: fileStore.loading, loaderHeight: 52, loaderRows: 5 }}
            layout={{ autoResize }}
        />
    );
};
export default observer(List);
