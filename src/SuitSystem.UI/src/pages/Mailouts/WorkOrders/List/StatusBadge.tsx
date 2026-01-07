import { makeStyles, tokens } from "@fluentui/react-components";
import { CheckIcon, ReadyIcon, WarningIcon } from "../../../../components/icons";

interface StatusBadgeProps {
    status: 'Failed' | 'Ready For Processing' | 'Processed'
}

export const useStatusBadgeStyles = makeStyles({
    fail: {
        color: tokens.colorStatusDangerForeground1,
    },
    warn: {
        color: tokens.colorBrandForeground1,
    },
    success: {
        color: tokens.colorStatusSuccessForeground1,
    }
});

const StatusBadge = ({ status }: StatusBadgeProps) => {
    const styles = useStatusBadgeStyles();
    if (status === 'Failed') {
        return <WarningIcon className={styles.fail} />
    } else if (status === 'Ready For Processing') {
        return <ReadyIcon className={styles.warn} />
    } else if (status === 'Processed') {
        return <CheckIcon className={styles.success} />
    }
    return (<></>)
}
export default StatusBadge;