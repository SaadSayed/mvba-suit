import { IUserGridView } from '../../../app/stores/interfaces';
import { userGridViewStorage } from '../../../app/stores/storage/storage';
import {
    makeStyles,
    tokens,
    ToolbarButton,
    ToolbarDivider,
    Tooltip
} from '@fluentui/react-components';
import { GridFilled, ListFilled } from '@fluentui/react-icons';
import { GridIcon, ListIcon } from '../../icons';

const useStyles = makeStyles({
    active: {
        color: tokens.colorBrandForeground1
    }
});

const GridViewSelector = ({
    setGridView,
    uniqueGridView
}: {
    setGridView: (view: IUserGridView) => void;
    // Optional prop to allow overriding the default grid view
    uniqueGridView?: IUserGridView | undefined;
}) => {
    const styles = useStyles();
    // Default to the user's stored grid view or the uniqueGridView if provided
    const userGridView = uniqueGridView
        ? uniqueGridView
        : userGridViewStorage.get();
    const setView = (view: IUserGridView) => {
        if (!uniqueGridView) {
            // If uniqueGridView is not provided, update the storage and dispatch an event
            // to notify other components of the change
            userGridViewStorage.set(view);
            window.dispatchEvent(new Event('gridView'));
        }
        setGridView(view);
    };

    return (
        <>
            <ToolbarDivider />
            <Tooltip relationship="label" content="Table view">
                <ToolbarButton
                    onClick={() => setView('tableView')}
                    data-testid="table-view-button"
                    icon={
                        userGridView === 'tableView' ? (
                            <ListFilled className={styles.active} />
                        ) : (
                            <ListIcon />
                        )
                    }
                />
            </Tooltip>
            <Tooltip relationship="label" content="Grid view">
                <ToolbarButton
                    onClick={() => setView('cardView')}
                    data-testid="card-view-button"
                    icon={
                        userGridView === 'cardView' ? (
                            <GridFilled className={styles.active} />
                        ) : (
                            <GridIcon />
                        )
                    }
                />
            </Tooltip>
        </>
    );
};
export default GridViewSelector;
