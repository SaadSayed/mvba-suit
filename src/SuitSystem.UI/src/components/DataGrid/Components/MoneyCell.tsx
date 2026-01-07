import { makeStyles } from "@fluentui/react-components";
import {Money} from "../../typography/Money";
import { numberCellStyles } from "./NumberCell";
import { isNumber } from "../../../app/utilities/strings/isNumber";

const MoneyCell = (props: { value: number | string }) => {
    const styles = numberCellStyles();

    if (!isNumber(props.value)) {
        return <div className={styles.cell}></div>;
    }
    return (
        <div
            className={styles.cell}
        >
            <Money value={props.value} />
        </div>
    );
}
export default MoneyCell;