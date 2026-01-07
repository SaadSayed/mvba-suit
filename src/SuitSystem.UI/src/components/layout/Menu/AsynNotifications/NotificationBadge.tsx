import { CounterBadge, makeStyles, ToolbarButton, Tooltip } from '@fluentui/react-components';
import { AlertIcon } from '../../../icons/AlertIcon';
import { Link } from "react-router-dom";
import { useStore } from '../../../../app/stores/store';
import { observer } from 'mobx-react-lite';

export const notificatioNBadgeStyles = makeStyles({
    container: {
        width: '55px',
        overflow: 'hidden',
    },
    badge: {
        position: 'relative',
        top: '5px',
        right: '20px',
    },
    icon: {}
});

const NotificationBadge = () => {
    const { notificationStore } = useStore();
    const { count } = notificationStore;

    const styles = notificatioNBadgeStyles();
    return (
        <div className={styles.container}>
            <Tooltip
                content={`You have ${count} unread notifications`}
                relationship="label"
            >
                <Link to="/notifications">
                    <ToolbarButton
                        id="menuimpactSettings"
                        appearance="subtle"
                        icon={<AlertIcon />}
                    >
                        {count > 0 && (
                            <>
                                <CounterBadge
                                    className={styles.badge}
                                    appearance="filled"
                                    color="danger"
                                >
                                    {count}
                                </CounterBadge>
                            </>
                        )}
                    </ToolbarButton>
                </Link>
            </Tooltip>
        </div>
    );
};
export default observer(NotificationBadge)
