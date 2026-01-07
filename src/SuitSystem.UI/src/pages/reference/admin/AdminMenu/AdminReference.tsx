import { MenuDivider } from '@fluentui/react-components';
import { HoldsRoutePath } from '../Holds/routes';
import { CreateNewButton } from './CreateNewButton';
import { AppsListIcon } from '../../../../components/icons/AppsListIcon';
import NavItemRoute from '../../../../components/layout/SideNav/Menu/NavItemRoute';
import { useStore } from '../../../../app/stores/store';
import { adminAttorneyPermissions } from '../../../../components/layout/Menu/ReferenceMenu/permissions';
import NavItemLink from '../../../../components/layout/SideNav/Menu/NavItemLink';

export const ADMIN_REFERENCE_TITLE = 'Admin Reference';

const AdminReference = () => {
    return (
        <>
            <NavItemLink href="/#/attorneys/">Attorneys</NavItemLink>
            <NavItemLink href="/#/eFileTexasSettings/">
                eFiling Settings
            </NavItemLink>
            <NavItemLink href="/#/entities/">Entities</NavItemLink>
            <NavItemLink href="/#/legalDocuments/">Legal Documents</NavItemLink>
            <NavItemLink href="/#/offices/">Offices</NavItemLink>
            <NavItemLink href="/#/penaltyAndInterestRates/">
                Penalty and Interest Rates
            </NavItemLink>
            <NavItemLink href="/#/users/">Users</NavItemLink>
            <MenuDivider />

            <NavItemLink href="/#/dashBoard/">Dashboard</NavItemLink>
            <NavItemRoute to={HoldsRoutePath.Holds}>Holds</NavItemRoute>
        </>
    );
};
export default AdminReference;
