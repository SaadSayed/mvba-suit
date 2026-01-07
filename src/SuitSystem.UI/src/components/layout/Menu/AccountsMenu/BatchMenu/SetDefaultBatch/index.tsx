import { MenuItem } from '@fluentui/react-components';
import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../../../app/stores/store';
import { RoutePath } from '../../../../../../pages/Batches/routes';
import NavItemRoute from '../../../../SideNav/Menu/NavItemRoute';

const SetDefaultBatch = () => {
    const { userStore } = useStore();
    const { orderedBatchList } = userStore;

    if (!orderedBatchList || orderedBatchList.length < 2) {
        return (
            <>
                <MenuItem id="lnkAddNewBatch" disabled>
                    Change Active Batch
                </MenuItem>
            </>
        );
    }
    return (
        <>
            <NavItemRoute to={RoutePath.ChangeActiveBatch}>
                Change Active Batch
            </NavItemRoute>
        </>
    );
};
export default observer(SetDefaultBatch);
