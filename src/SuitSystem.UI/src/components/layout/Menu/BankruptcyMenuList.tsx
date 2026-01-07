import { useStore } from '../../../app/stores/store';
import { FilterIcon, SearchIcon } from '../../icons';
import NavItemRoute from '../SideNav/Menu/NavItemRoute';
import CreateCaseButton from '../../../pages/Bankruptcy/controls/CreateCaseButton';
import { bankruptcyPermissions } from './ReferenceMenu/permissions';
import { useLocation } from "react-router-dom";
import { SearchSparkleColor } from '@fluentui/react-icons';

const BankruptcyMenuList = () => {
    const { userStore } = useStore();
    const { effectiveUserPermissions } = userStore;
    const editPermissions = bankruptcyPermissions(effectiveUserPermissions);
    const location = useLocation();
    const isSearchPage = location.pathname.includes('search');
    return (
        <>
            <NavItemRoute
                to="/bankruptcy/search"
                icon={isSearchPage ? <SearchSparkleColor /> : <SearchIcon />}
                resetTitle
            >
                Search
            </NavItemRoute>
            <NavItemRoute
                to="/bankruptcy/advanced-search"
                icon={<FilterIcon />}
                resetTitle
            >
                Advanced Search
            </NavItemRoute>
            {editPermissions && <CreateCaseButton />}
        </>
    );
};
export default BankruptcyMenuList;
