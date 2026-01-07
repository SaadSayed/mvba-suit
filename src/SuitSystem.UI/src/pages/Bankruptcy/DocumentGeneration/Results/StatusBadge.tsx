import { AlertType } from "../../../../app/interfaces/AlertType";
import { CheckIcon, ReadyIcon, WarningIcon } from "../../../../components/icons";
import { useStatusBadgeStyles } from "../../../Mailouts/WorkOrders/List/StatusBadge";

const StatusBadge = ({ status }: { status: string}) => {
    const styles = useStatusBadgeStyles();
    if (status === AlertType.Danger) {
        return <WarningIcon className={styles.fail} />
    } else if (status === AlertType.Warning)  {
        return <ReadyIcon className={styles.warn} />
    }
    return (<CheckIcon className={styles.success} />)
}
export default StatusBadge;

