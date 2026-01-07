import React from 'react';
import { adminPermissions } from '../permissions';
import Attorneys from './Attorneys';
import Dashboard from './Dashboard';
import EFillingSettings from './EFillingSettings';
import Entities from './Entities';
import MoreAdminButtons from './MoreAdminButtons';
import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../../app/stores/store';
import {
    Menu,
    MenuGroupHeader,
    MenuItem,
    MenuItemLink,
    MenuList,
    MenuPopover,
    MenuTrigger
} from '@fluentui/react-components';
import NaveItemRoute from '../../../SideNav/Menu/NavItemRoute';

/**
 * Admin Reference Menu
 * NOTE: This section has several permission bugs.
 * Some of nested permissions in this section are unreacable
 * For example a user with ToChangeFilingStatus must also have at least one permission from the 'adminPermission'
 * @returns Admin sub menu list.
 */
const Admin: React.FC = () => {
    const { userStore } = useStore();
    const { effectiveUserPermissions } = userStore;

    if (adminPermissions(effectiveUserPermissions)) {
        return (
            <Menu>
         <MenuTrigger disableButtonEnhancement>
                    <MenuItem>Admin</MenuItem>
                </MenuTrigger>
                <MenuPopover>
                <MenuList>
                    <Attorneys />
                    <Dashboard />
                    <EFillingSettings />
                    <Entities />
                    <NaveItemRoute id="lnkHoldsList" to="/holds">
                        Holds
                    </NaveItemRoute>
                    <MoreAdminButtons />
                    <MenuItemLink
                        href="/ReleaseNotes/index.html"
                        target="_ReleaseNotes"
                    >
                        Release Notes
                    </MenuItemLink>
                </MenuList>
                </MenuPopover>
            </Menu>
        );
    }
    return <></>;
};
export default observer(Admin);
