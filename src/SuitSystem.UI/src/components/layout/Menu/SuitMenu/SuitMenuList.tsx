import { useStore } from '../../../../app/stores/store';
import CreateCase from './CreateCase';
import MyWorkingSets from './WorkingSetsMenu/MyWorkingSets';
import { MenuDivider, MenuGroupHeader } from '@fluentui/react-components';
import NavItemLink from '../../SideNav/Menu/NavItemLink';
import Menu from '..';
import SuitReference from '../../../../pages/reference/ReferencePageMenu/SuitReference';
const SuitMenuList = () => {
    const { userStore } = useStore();
    const { effectiveUserPermissions } = userStore;

    return (
        <>
            <CreateCase />
            <NavItemLink href="/#/caseSearch/">Search Cases</NavItemLink>
            <NavItemLink href="/#/sales/">Sales</NavItemLink>
            <NavItemLink href="/#/settings/">Settings</NavItemLink>
            <NavItemLink href="/#/advancedSearch/">
                Advanced Case Search
            </NavItemLink>
            {(effectiveUserPermissions.canEFile ||
                effectiveUserPermissions.isAdmin) && (
                <NavItemLink href="/#/eFileTexasFilings/">
                    View eFiling Queue
                </NavItemLink>
            )}
            <MenuDivider />
            <MyWorkingSets />
            <MenuDivider />
              <MenuGroupHeader>Reference</MenuGroupHeader>
            <SuitReference />
        </>
    );
};
export default SuitMenuList;
