import { useStore } from '../../app/stores/store';
import BankruptcyReferenceMenu from './ReferencePageMenu/BankruptcyReference';
import SuitReferenceMenu from './ReferencePageMenu/SuitReference';
import { MenuDivider, MenuGroupHeader } from '@fluentui/react-components';
import AdminReferenceMenu from './admin/AdminMenu/AdminReference';
import NavItemLink from '../../components/layout/SideNav/Menu/NavItemLink';

export const ReferencePageMenu = () => {
    const { userStore } = useStore();
    const { effectiveUserPermissions } = userStore;
    const adminPermission = effectiveUserPermissions.isAdmin;
    return (
        <>
            {adminPermission && (
                <>
                    <MenuGroupHeader>Administration</MenuGroupHeader>
                    <AdminReferenceMenu />
                    <MenuDivider />
                </>
            )}
            <MenuGroupHeader>Suit</MenuGroupHeader>
            <SuitReferenceMenu />
            <MenuDivider />

            <MenuGroupHeader>Bankruptcy</MenuGroupHeader>
            <BankruptcyReferenceMenu />
            <MenuDivider />
            <NavItemLink href="/ReleaseNotes/index.html">
                Release Notes
            </NavItemLink>
            <div style={{ height: '400px' }} />
        </>
    );
};

const ReferenceHome = () => {
    return (
        <>
            <div></div>
        </>
    );
};
export default ReferenceHome;
