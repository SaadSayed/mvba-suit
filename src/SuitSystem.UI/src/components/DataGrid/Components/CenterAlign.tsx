import { makeStyles } from "@fluentui/react-components";
import { ReactNode } from "react";

export const useStyles = makeStyles({
    cell: {
        width: '100%',
        textAlign: 'center',
    }
});

const CenterAlign = (props: { children: ReactNode }) => {
    const styles = useStyles();
    return (
        <div
            className={styles.cell}
        >
            {props.children}
        </div>
    );
}
export default CenterAlign;