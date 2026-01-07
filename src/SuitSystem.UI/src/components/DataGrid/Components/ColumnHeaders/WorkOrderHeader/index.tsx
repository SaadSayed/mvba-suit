import { Button, makeStyles, tokens } from "@fluentui/react-components";
import HeaderSortIcon from "./HeaderSortIcon";
import { SortByParams } from "../../../../../app/stores/mailoutStore/interfaces";

interface HeaderProps {
    name: string;
    sortParam: SortByParams;
    setSortBy: () => void;
}

export const useWorkOrderHeaderStyles = makeStyles({
    button: {
        margin: '0px',
        position: 'relative',
        left: '-5px',
        width: '100%',
        minHeight: '20px',
        textAlign: 'left',
        paddingLeft: '5px',
        cursor: 'pointer',
        paddingTop: '5px',
        paddingBottom: '5px',
        ':hover': {
            backgroundColor: tokens.colorNeutralBackground1Hover
          },
    }
});

const Header = ({ name, sortParam, setSortBy}: HeaderProps) => {
    const styles = useWorkOrderHeaderStyles();
    return (<>
        <div
            onClick={setSortBy}
            className={styles.button}
        >
            {name}{' '}
            <HeaderSortIcon sortParam={sortParam} />
        </div>
    
    </>)
}
export default Header;