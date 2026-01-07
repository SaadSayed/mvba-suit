import { MenuItem } from "@fluentui/react-components";
import { RoutePath } from "../../../../../../pages/WorkingSets/routes";
import { observer } from "mobx-react-lite";
import { useStore } from "../../../../../../app/stores/store";
import NavItemRoute from "../../../../SideNav/Menu/NavItemRoute";

const SetDefaultBatch = () => {
    const { userStore } = useStore();
    const { orderedWorkingSetsList } = userStore;

    if (!orderedWorkingSetsList || orderedWorkingSetsList.length < 2) {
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
            <NavItemRoute to={RoutePath.ChangeActiveWorkingSet}>
                Change Active Working Set
            </NavItemRoute>
        </>
    );
};
export default observer(SetDefaultBatch);
