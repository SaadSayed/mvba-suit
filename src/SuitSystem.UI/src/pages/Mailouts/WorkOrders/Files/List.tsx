import { observer } from 'mobx-react-lite';
import { IWorkOrderFile } from '../../../../app/interfaces/IFile';
import { useMailoutStore } from '../../../../app/stores/mailoutStore';
import {
    TableCell,
    TableCellActions,
    TableCellLayout,
    TableColumnDefinition,
    TableRowId,
    createTableColumn,
    makeStyles,
    shorthands
} from '@fluentui/react-components';
import FI from '../../../../components/Form/FileUpload/FileIcon';
import { compareAsc } from 'date-fns';
import { DataGrid } from '../../../../components/DataGrid';

import ActionMenu from './Upload/ActionMenu';
import { useParams } from 'react-router-dom';
import Debug from 'debug';
import { fileTableItemArr } from './fileTableItemArr';
import { formatDate } from '../../../../app/utilities/date/formatDate';
import { CommonListActionRow } from '../../../../components/FormPage/common/CommonListActionRow';
import { useState } from 'react';

const log = Debug('pages:Mailouts:WorkOrders:FileList');
const useStyles = makeStyles({
    fileName: {
        cursor: 'pointer',
        ...shorthands.textDecoration('underline')
    }
});

const List = () => {
    const { fileStore } = useMailoutStore();
    const { id } = useParams<{ id: string }>();
    const [selections, setSelections] = useState<TableRowId[]>([]);
    const files = fileStore.fileList;
    const styles = useStyles();
    const columns: TableColumnDefinition<IWorkOrderFile>[] = [
        createTableColumn<IWorkOrderFile>({
            columnId: 'icon',
            compare: (a, b) => {
                return a.name.localeCompare(b.name);
            },
            renderHeaderCell: () => {
                return 'File';
            },
            renderCell: (item) => {
                return (
                    <TableCellLayout
                        truncate
                        media={
                            <div
                                onClick={() => fileStore.downloadFile(item.id)}
                            >
                                <FI file={new File(['file'], item.name)} />
                            </div>
                        }
                    >
                        <div
                            className={styles.fileName}
                            onClick={() => fileStore.downloadFile(item.id)}
                        >
                            {item.name}
                        </div>

                        <TableCellActions>
                            <ActionMenu
                                workOrderId={item.workOrderId}
                                fileId={item.id}
                            />
                        </TableCellActions>
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IWorkOrderFile>({
            columnId: 'description',
            compare: (a, b) => {
                return a.description.localeCompare(b.description);
            },
            renderHeaderCell: () => {
                return 'Description';
            },
            renderCell: (item) => {
                return (
                    <TableCellLayout truncate>
                        {item.description}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IWorkOrderFile>({
            columnId: 'isPublic',
            compare: (a, b) => {
                return a.isPublic
                    .toString()
                    .localeCompare(b.isPublic.toString());
            },
            renderHeaderCell: () => {
                return 'Is Public';
            },
            renderCell: (item) => {
                return (
                    <TableCellLayout truncate>
                        {item.isPublic ? 'Yes' : 'No'}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IWorkOrderFile>({
            columnId: 'createDate',
            compare: (a, b) => {
                return compareAsc(
                    new Date(a.createDate),
                    new Date(b.createDate)
                );
            },
            renderHeaderCell: () => {
                return 'Created';
            },
            renderCell: (item) => {
                return (
                    <TableCellLayout truncate>
                      {formatDate(item.createDate)} <br/>
                      {item.createdBy.label}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IWorkOrderFile>({
            columnId: 'updateDate',
            compare: (a, b) => {
                return compareAsc(
                    new Date(a.updateDate),
                    new Date(b.updateDate)
                );
            },
            renderHeaderCell: () => {
                return 'Updated';
            },
            renderCell: (item) => {
                return (
                    <TableCellLayout truncate>
                      {formatDate(item.updateDate)} <br/>
                      {item.updatedBy.label}
                    </TableCellLayout>
                );
            }
        }),
    ];

    const columnSizingOptions = {
        icon: {
            minWidth: 100,
            idealWidth: 200,
            maxWidth: 600
        },
        description: {
            minWidth: 200,
            idealWidth: 300,
            maxWidth: 600
        }
    };

    return (
        <>
            <DataGrid<IWorkOrderFile>
                items={files}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                csv={{ getItemArray: fileTableItemArr }}
                toolbar={{
                    action: (
                        <CommonListActionRow
                            selections={selections}
                            editPermissions={true}
                            onDelete={fileStore.deleteFile}
                            name="file(s)"
                            newButtonText="Upload File"
                            includeNewButton
                        />
                    )
                }}
                selection={{ selectionMode: 'multiselect', selections, onSelect: setSelections }}
                loading={{ isLoading: fileStore.loading, loaderHeight: 52, loaderRows: 5 }}
            />
        </>
    );
};
export default observer(List);
