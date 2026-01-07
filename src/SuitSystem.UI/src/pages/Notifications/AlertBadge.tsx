import { makeStyles, tokens } from "@fluentui/react-components";
import { AlertType } from "../../app/interfaces/AlertType";
import { CheckIcon, InfoIcon, ReadyIcon, WarningIcon } from "../../components/icons";

interface AlertBadgeProps {
    alertType: string
}

const useStyles = makeStyles({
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

const AlertBadge = ({ alertType }: AlertBadgeProps) => {
    const styles = useStyles();
    if (alertType === AlertType.Danger) {
        return <WarningIcon className={styles.fail} />
    } else if (alertType === AlertType.Warning) {
        return <InfoIcon className={styles.warn} />
    }
    return (<CheckIcon className={styles.success} />)
}
export default AlertBadge;