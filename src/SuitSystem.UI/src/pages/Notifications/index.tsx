import {
    createTableColumn,
    makeStyles,
    TableCellLayout,
    TableColumnDefinition,
    TableRowId,
    tokens,
    ToolbarButton,
    Tooltip,
} from '@fluentui/react-components';
import { useStore } from '../../app/stores/store';
import { format } from 'date-fns';
import { IAsyncNotification } from '../../app/stores/storage/AsynNotifications/interface';
import { DataGrid } from '../../components/DataGrid';
import { useState } from 'react';
import { MailIcon } from '../../components/icons';
import { DeleteButton } from '../../components/Toolbar/Components/DeleteButton';
import AlertBadge from './AlertBadge';

const useStyles = makeStyles({
    readText: {
        color: tokens.colorNeutralForeground1
    },
    unreadText: {
        fontWeight: 'bold'
    }
});

const Notifications = () => {
    const { notificationStore } = useStore();

    const notifications: IAsyncNotification[] =
        notificationStore.notificationList;

    const [selections, setSelections] = useState<TableRowId[]>([]);
    const styles = useStyles();

    const columns: TableColumnDefinition<IAsyncNotification>[] = [
        createTableColumn<IAsyncNotification>({
            columnId: 'Message',
            compare: (a, b) => a.text.localeCompare(b.text),
            renderHeaderCell: () => 'Message',
            renderCell: (notification) => {
                return (
                    <TableCellLayout
                        media={<AlertBadge alertType={notification.type} />}
                        truncate
                    >
                        <span
                            className={
                                notification.isRead
                                    ? styles.readText
                                    : styles.unreadText
                            }
                        >
                            {notification.text}
                        </span>
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IAsyncNotification>({
            columnId: 'Date',
            compare: (a, b) => a.date.localeCompare(b.date),
            renderHeaderCell: () => 'Date',
            renderCell: (notification) => {
                return (
                    <TableCellLayout truncate>
                        {format(notification.date, 'MM/dd/yyyy hh:mm a')}
                    </TableCellLayout>
                );
            }
        })
    ];

    const columnSizingOptions = {
        Message: {
            idealWidth: 500
        },
        Date: {
            idealWidth: 200
        }
    };

    const Actions = () => {
        return (
            <>
                <Tooltip content="Toggle read | unread" relationship="label">
                    <ToolbarButton
                        icon={<MailIcon />}
                        onClick={() => {
                            notificationStore.toggleIsRead(
                                selections as string[]
                            );
                            setSelections([]);
                        }}
                        disabled={selections.length === 0}
                    />
                </Tooltip>
                <DeleteButton
                    subtitle="Are you sure you want to delete the selected notifications? This action cannot be undone."
                    onClick={async () => {
                        notificationStore.removeNotifications(
                            selections as string[]
                        );
                        setSelections([]);
                    }}
                    disabled={selections.length === 0}
                />
            </>
        );
    };

    return (
        <DataGrid<IAsyncNotification>
            items={notifications}
            columns={columns}
            columnSizingOptions={columnSizingOptions}
            toolbar={{ action: <Actions /> }}
            selection={{ selectionMode: 'multiselect', onSelect: setSelections, selections }}
            loading={{ isLoading: notificationStore.loading }}
        />
    );
};
export default Notifications;
