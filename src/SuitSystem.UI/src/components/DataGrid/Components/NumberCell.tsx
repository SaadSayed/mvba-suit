import { makeStyles } from "@fluentui/react-components";
import {Number} from "../../typography/Number";

export const numberCellStyles = makeStyles({
    cell: {
        width: '100%',
        textAlign: 'right',
    }
});
const NumberCell = (props: { value: number | string }) => {
    const styles = numberCellStyles();
    return (
        <div
            className={styles.cell}
        >
            <Number value={props.value} />
        </div>
    );
}
export default NumberCell;