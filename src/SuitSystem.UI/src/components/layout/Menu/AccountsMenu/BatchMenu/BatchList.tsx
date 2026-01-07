import Debug from 'debug';
import { observer } from 'mobx-react-lite';

import { ListItem } from '../../../../../TypeScript/ListItem';
import { useStore } from '../../../../../app/stores/store';
import { truncateString } from '../../../../../app/utilities/text/truncateString';
import MenuLoader from '../../MenuLoader';
import { MenuItemLink, MenuItem, Badge, makeStyles } from '@fluentui/react-components';
import { BATCHCOUNT } from '../../../../../app/utilities/constants';

const log = Debug('app:layout:Menu:AccountsMenu:BatchMenu:BatchList');

export interface Props {
    batchList: ListItem[];
    defaultId?: string;
}

const useStyles = makeStyles({
    badge: {
        paddingLeft: '10px'
    }
})

export const List = ({ batchList, defaultId }: Props) => {
    const styles = useStyles();
    const len = batchList.length > BATCHCOUNT ? BATCHCOUNT : batchList.length;
    const arr = [];

    for (let i = 0; i < len; i++) {
        arr.push(
            <MenuItemLink
                key={i}
                href={`/#/batch/${batchList[i].Identifier}/edit`}
                className="dropdown-batchList[i]"
            >
                {truncateString(batchList[i].DisplayText, 15)}
                {defaultId === batchList[i].Identifier && (
                    <span>
                        <span className={styles.badge} />
                        <Badge shape="rounded">Active</Badge>
                    </span>
                )}
            </MenuItemLink>
        );
    }
    return <>{arr}</>;
};

const BatchList = () => {
    const { userStore } = useStore();
    const { orderedBatchList, defaultBatchId, userBatchesLoading } = userStore;

    if (!orderedBatchList)
        return <MenuItem disabled>No Batches</MenuItem>;
    log('user settings', defaultBatchId);
    return (
        <>
            {userBatchesLoading && (
                <MenuLoader />
            )}
            <List batchList={orderedBatchList} defaultId={defaultBatchId} />
        </>
    );
};
export default observer(BatchList);
