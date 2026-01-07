import { RoutePath } from './routes';
import { DocumentIcon } from '../../components/icons/DocumentIcon';
import { AppsListIcon } from '../../components/icons/AppsListIcon';
import { MenuItemLink } from '@fluentui/react-components';
import SetDefaultBatch from './ChangeActiveBatch/Button';
import NavItemRoute from '../../components/layout/SideNav/Menu/NavItemRoute';

const BatchMenu = () => {
    return (
        <>
            <MenuItemLink
                id="lnkBatches"
                className="dropdown-item"
                href="/#/batches/"
                icon={<AppsListIcon />}
            >
                My Batches
            </MenuItemLink>
            <SetDefaultBatch />
            <NavItemRoute to={RoutePath.NewBatch} icon={<DocumentIcon />}>
                New Batch
            </NavItemRoute>
        </>
    );
};
export default BatchMenu;
