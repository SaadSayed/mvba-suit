import { DocumentRegular } from '@fluentui/react-icons';
import {
    TableColumnDefinition,
    createTableColumn,
    TableCellLayout,
    TableCellActions,
    MenuItem,
    makeStyles,
    tokens,
} from '@fluentui/react-components';
import { ILetterTemplateListItem } from './interfaces';
import { PrioritySortSubMenu } from './PrioritySortMenu';
import { observer } from 'mobx-react-lite';
import { RoutePath } from '../../routes';
import DataGridLink from '../../../../components/DataGrid/Components/DataGridLink';
import { useMailoutStore } from '../../../../app/stores/mailoutStore';
import React from 'react';
import { useMailoutStyles } from '../../styles';
import { StatusIcon } from '../../../../components/icons';
import NewLinkButton from '../../../../components/buttons/NewLinkButton';
import ControlledContextButton from '../../../../components/ContextMenu/ControlledContextButton';
import { DataGrid } from '../../../../components/DataGrid';

const useStyles = makeStyles({
    container: {
        display: 'block'
    },
    active: {
        color: tokens.colorPaletteGreenForeground1
    },
    inactive: {
        color: tokens.colorStatusDangerForeground1
    }
});

const List = () => {
    const { letterTemplateStore } = useMailoutStore();
    const items: ILetterTemplateListItem[] =
        letterTemplateStore.LetterTemplateList;

    const className = useMailoutStyles();

    const columns: TableColumnDefinition<ILetterTemplateListItem>[] = [
        createTableColumn<ILetterTemplateListItem>({
            columnId: 'name',
            compare: (a, b) => {
                return a.name.localeCompare(b.name);
            },
            renderHeaderCell: () => {
                return 'Name';
            },
            renderCell: (item) => {
                const [open, setOpen] = React.useState(false);

                const styles = useStyles();
                const ROUTE = `${RoutePath.LetterTemplates}/${item.id}`;
                return (
                    <TableCellLayout
                        media={
                            <DocumentRegular
                                className={className.letterTemplateIcon}
                            />
                        }
                        truncate
                        appearance="primary"
                    >
                        <DataGridLink to={ROUTE}>{item.name}</DataGridLink>
                        <TableCellActions>
                            <ControlledContextButton
                                open={open}
                                setOpen={setOpen}
                                menuList={
                                    <>
                                        <MenuItem
                                            onClick={() => {
                                                letterTemplateStore.toggleIsActive(
                                                    item.id
                                                ),
                                                    setOpen(false);
                                            }}
                                            icon={
                                                <StatusIcon
                                                    className={
                                                        item.status === 'Active'
                                                            ? styles.inactive
                                                            : styles.active
                                                    }
                                                />
                                            }
                                        >
                                            {item.status === 'Active'
                                                ? 'Deactivate'
                                                : 'Reactivate'}
                                        </MenuItem>

                                        <PrioritySortSubMenu
                                            sortNumber={item.displayOrderNumber}
                                            setOpen={setOpen}
                                        />
                                    </>
                                }
                            />
                        </TableCellActions>
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<ILetterTemplateListItem>({
            columnId: 'status',
            compare: (a, b) => {
                return a.status.localeCompare(b.status);
            },
            renderHeaderCell: () => {
                return 'Status';
            },
            renderCell: (item) => {
                return <TableCellLayout>{item.status}</TableCellLayout>;
            }
        }),
        createTableColumn<ILetterTemplateListItem>({
            columnId: 'sortOrder',
            compare: (a, b) => {
                return a.displayOrderNumber - b.displayOrderNumber;
            },
            renderHeaderCell: () => {
                return 'Sort Priority';
            },

            renderCell: (item) => {
                return item.displayOrderNumber.toString();
            }
        })
    ];

    const columnSizingOptions = {
        name: {
            minWidth: 300,
            idealWidth: 400,
            maxWidth: 600
        },
        status: {
            idealWidth: 100
        },
        sortOrder: {}
    };

    return (
        <>
            <DataGrid<ILetterTemplateListItem>
                items={items}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                layout={{ className: useStyles().container }}
                toolbar={{
                    action: (
                        <NewLinkButton
                            to={RoutePath.NewLetterTemplate}
                            tooltip="Create Letter Template"
                        />
                    )
                }}
                loading={{ isLoading: letterTemplateStore.loading }}
            />
        </>
    );
};
export default observer(List);
