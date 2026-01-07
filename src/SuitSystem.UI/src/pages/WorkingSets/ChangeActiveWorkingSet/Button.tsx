import { MenuItem } from '@fluentui/react-components';
import Debug from 'debug';import { observer } from 'mobx-react-lite';
import { useStore } from '../../../app/stores/store';
import { RoutePath } from '../routes';
import { CheckIcon } from '../../../components/icons';
import { MultiselectIcon } from '../../../components/icons/MultiselectIcon';
import NavItemRoute from '../../../components/layout/SideNav/Menu/NavItemRoute';

const SetDefaultBatch = () => {
    const { userStore } = useStore();
    const { orderedWorkingSetsList } = userStore;

    if (!orderedWorkingSetsList || orderedWorkingSetsList.length < 2) {
        return (
            <>
                <MenuItem id="lnkAddNewBatch" disabled
                    icon={<MultiselectIcon />}
                >
                    Change Active
                </MenuItem>
            </>
        );
    }
    return (
        <>
            <NavItemRoute to={RoutePath.ChangeActiveWorkingSet}
                icon={<MultiselectIcon />}
            >
                Change Active
            </NavItemRoute>
        </>
    );
};
export default observer(SetDefaultBatch);
