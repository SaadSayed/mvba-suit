import { makeStyles } from "@fluentui/react-components";
import { numberCellStyles } from "./NumberCell";
import { Percent } from "../../typography/Percent";

const PercentCell = (props: { value: number }) => {
    const styles = numberCellStyles();
    return (
        <div
            className={styles.cell}
        >
            <Percent value={props.value} />
        </div>
    );
}
export default PercentCell;