import { RoutePath } from '../routes';
import { AppsListIcon } from '../../../components/icons/AppsListIcon';
import { MenuDivider, MenuGroupHeader, MenuList } from '@fluentui/react-components';
import { useMailoutStyles } from '../styles';
import NavItemRoute from '../../../components/layout/SideNav/Menu/NavItemRoute';
import CreateNewButton from './CreateNewButton';
import WorkOrderSearchHistory from './WorkOrderSearchHistory';
import NavItemLink from '../../../components/layout/SideNav/Menu/NavItemLink';

const MailoutsBaseRouteMenu = () => {
    const className = useMailoutStyles();
    return (
        <>
            <MenuList>
                <NavItemRoute
                    to={RoutePath.WorkOrders}
                    icon={<AppsListIcon className={className.workOrderIcon} />}
                    resetTitle
                >
                    Work Orders
                </NavItemRoute>
                <NavItemRoute
                    to={RoutePath.LetterTemplates}
                    resetTitle
                    icon={
                        <AppsListIcon
                            className={className.letterTemplateIcon}
                        />
                    }
                >
                    Letter Templates
                </NavItemRoute>
                <NavItemRoute
                    to={RoutePath.JurisdictionDefaults}
                    resetTitle
                    icon={
                        <AppsListIcon className={className.jurisdictionIcon} />
                    }
                >
                    Jurisdiction Defaults
                </NavItemRoute>
                <MenuDivider />
                <CreateNewButton />
                <br />
                <br />
                <MenuGroupHeader>Reference</MenuGroupHeader>
                <NavItemLink 
                    href="#/jurisdictions/"
                    icon={<AppsListIcon />}
                >
                    Jurisdictions
                </NavItemLink>
                <NavItemLink 
                    href="#/offices/"
                    icon={<AppsListIcon />}
                >
                    Offices
                </NavItemLink>
            </MenuList>
        </>
    );
};
export default MailoutsBaseRouteMenu;
