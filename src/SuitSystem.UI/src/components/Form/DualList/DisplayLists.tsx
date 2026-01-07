
import { makeStyles, mergeClasses } from "@fluentui/react-components";
import { IListOption } from "../../../app/interfaces/IListOption";
import LHSList from "./LHSList";
import RHSList from "./RHSList";

export interface IDisplayListsProps {
    list: IListOption[];
    values: string[];
}

export const useColumnStyles = makeStyles({
    row: {
        display: 'flex',
        flexDirection: 'row',
        flexWrap: 'wrap',
        width: '100%',
      
    },
    column: {
        display: 'flex',
        flexDirection: 'column',
        flex: '1',
    }
});

const useBorderStyles = makeStyles({
    borderBox: {
            maxHeight: '300px',
          overflowY: 'auto',
          border: '1px solid #ccc',
          padding: '8px',
          marginRight: '8px'
    }
});



const DisplayLists = (props: IDisplayListsProps) => {
    const styles = useColumnStyles();
    const borderStyles = useBorderStyles();
    const columnStyles = mergeClasses(styles.column, borderStyles.borderBox);
    return (<div className={styles.row}>
        <div className={columnStyles}>
            <LHSList list={props.list} values={props.values} />
        </div>
        <div className={columnStyles}>
            <RHSList list={props.list} values={props.values} />
        </div>
    </div>);
}
export default DisplayLists;