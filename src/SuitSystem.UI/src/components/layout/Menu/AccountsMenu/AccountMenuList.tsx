import { MenuDivider } from '@fluentui/react-components';
import { useStore } from '../../../../app/stores/store';
import BatchMenu from './BatchMenu';
import NavItemLink from '../../SideNav/Menu/NavItemLink';

const AccountMenuList = () => {
    const { userStore } = useStore();
    const { effectiveUserPermissions } = userStore;

    return (
        <>
            {(effectiveUserPermissions.isAdmin ||
                effectiveUserPermissions.canManageDataloads) && (
                <NavItemLink href="/#/dataloads/">
                    Dataloads
                </NavItemLink>
            )}
            {(effectiveUserPermissions.isAdmin ||
                effectiveUserPermissions.canRequestMassMail) && (
                <NavItemLink href="/#/importAccounts/">
                    Import Accounts
                </NavItemLink>
            )}
            {effectiveUserPermissions.isAdmin && <MenuDivider />}
            <NavItemLink href="/#/accounts/">
                Search Accounts
            </NavItemLink>
            <NavItemLink href="/#/substantialList/">
                Substantial List
            </NavItemLink>
            {effectiveUserPermissions.isAdmin && (
                <NavItemLink  href="/#/holdReport/">
                    Hold Report
                </NavItemLink>
            )}
            {effectiveUserPermissions.isAdmin && <MenuDivider />}
            <BatchMenu />
        </>
    );
};
export default AccountMenuList;
