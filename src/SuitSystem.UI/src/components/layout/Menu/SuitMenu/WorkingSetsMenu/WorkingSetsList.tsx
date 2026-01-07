import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../../app/stores/store';

import { ListItem } from '../../../../../TypeScript/ListItem';
import Debug from 'debug';
import { truncateString } from '../../../../../app/utilities/text/truncateString';
import MenuLoader from '../../MenuLoader';
import { MenuItemLink, Badge, makeStyles, MenuItem } from '@fluentui/react-components';
import { WORKINGSETCOUNT } from '../../../../../app/utilities/constants';
const log = Debug('app:layout:Menu:SuitMenu:WorkingSetsMenu:WorkingSetsList');

interface Props {
    workingsSetsList: ListItem[];
    defaultId?: string;
}
const useStyles = makeStyles({
    badge: {
        paddingLefft: "10px"
    }
})

export const List = ({ workingsSetsList, defaultId }: Props) => {
    const styles = useStyles();
    const len = workingsSetsList?.length > WORKINGSETCOUNT ? WORKINGSETCOUNT : workingsSetsList.length;
    const arr = [];
    for (let i = 0; i < len; i++) {
            arr.push(
                <MenuItemLink
                    key={i}
                    href={`/#/workingSet/${workingsSetsList[i].Identifier}/edit`}
                   
                >
                    {truncateString(workingsSetsList[i].DisplayText, 15)}
                    {defaultId === workingsSetsList[i].Identifier && (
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

const WorkingSetList = () => {
    const { userStore } = useStore();
    const { orderedWorkingSetsList, defaultWorkingSetId,  userWorkingSetsLoading } =
        userStore;

    if (!orderedWorkingSetsList || orderedWorkingSetsList.length === 0) {
        return <MenuItem disabled>No Working Sets</MenuItem>;
    }

    return (
        <>
            {userWorkingSetsLoading && (
               <MenuLoader />
            )}
            <List
                workingsSetsList={orderedWorkingSetsList}
                defaultId={defaultWorkingSetId}
            />
        </>
    );
};
export default observer(WorkingSetList);
