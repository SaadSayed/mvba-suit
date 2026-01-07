import { RoutePath } from "./routes";
import { DocumentIcon } from "../../components/icons/DocumentIcon";
import { AppsListIcon } from "../../components/icons/AppsListIcon";
import { MenuItemLink } from "@fluentui/react-components";
import ChangeActiveWorkingSet from "./ChangeActiveWorkingSet/Button";
import NavItemRoute from "../../components/layout/SideNav/Menu/NavItemRoute";

const WorkingSetMenu = () => {
    return (
        <>
            <MenuItemLink
                id="lnkBatches"
                href="/#/workingSets/"
                icon={<AppsListIcon />}
            >
                My Working Sets 
            </MenuItemLink>   
            <ChangeActiveWorkingSet />   
            <NavItemRoute
                to={RoutePath.NewWorkingSet}
                icon={<DocumentIcon />}
            >
               New Working Set
            </NavItemRoute>
        </>
    );
};
export default WorkingSetMenu;
