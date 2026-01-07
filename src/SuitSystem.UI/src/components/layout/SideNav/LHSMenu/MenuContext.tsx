import BankruptcyBaseRouteMenu from "../../../../pages/Bankruptcy/controls/BaseRouteMenu";
import MailoutsBaseRouteMenu from "../../../../pages/Mailouts/controls/BaseRouteMenu";
import { ReferencePageMenu } from "../../../../pages/reference";
import AdminReference from "../../../../pages/reference/ReferencePageMenu/HomePageCards/AdminReference";
import SettingsMenu from "../../../../pages/Settings/Menu";
import AccountMenuList from "../../Menu/AccountsMenu/AccountMenuList";
import ReportsMenuList from "../../Menu/ReportsMenuList";
import SuitMenuList from "../../Menu/SuitMenu/SuitMenuList";

export type MenuContextType = 'bankruptcy' | 'reference' | 'suits'| 'reports' | 'accounts' | 'mailouts' | 'settings' | 'iMPACT' | 'admin';

export interface IMenuContextProps {
    context: MenuContextType;
}

const MenuContext = (props: IMenuContextProps) => {
    if (props.context === 'bankruptcy') {
        return <BankruptcyBaseRouteMenu />;
    }
    else if (props.context === 'reference') {
        return <ReferencePageMenu />;
    }
    else if (props.context === 'suits'){
        return <SuitMenuList />;
    }
    else if (props.context === 'reports') { 
        return <ReportsMenuList />;
    }
    else if (props.context === 'accounts') {
        return <AccountMenuList />;
    }
    else if (props.context === 'mailouts') {
        return <MailoutsBaseRouteMenu />;
    }
    else if (props.context === 'settings') {
         return <SettingsMenu />;
    } else if (props.context === 'admin') {
        return  <ReferencePageMenu />;
    }
    return <></>;
}
export default MenuContext;