import { MenuDivider } from "@fluentui/react-components";
import { ContactCardIcon } from "../../../components/icons";
import { ShieldPersonIcon } from "../../../components/icons/ShieldPersonIcon";
import NavItemRoute from "../../../components/layout/SideNav/Menu/NavItemRoute";
import { SettingsRoutePath } from "../routes";
import { NotificationsRoutePath } from "../../Notifications/routes";
import { AlertIcon } from "../../../components/icons/AlertIcon";
import { AccessibilityIcon } from "../../../components/icons/AccessibilityIcon";

const SettingsMenu = () => {
    return (<div>
            <NavItemRoute to={SettingsRoutePath.Accessibility} icon={<AccessibilityIcon />}>
                Accessibility
            </NavItemRoute>
            <NavItemRoute to={SettingsRoutePath.Profile} icon={<ContactCardIcon />}>
                Profile
            </NavItemRoute>
            <NavItemRoute to={SettingsRoutePath.Permissions} icon={<ShieldPersonIcon />}>
                Permissions
            </NavItemRoute>
            <MenuDivider />
            <NavItemRoute to={NotificationsRoutePath.Notifications} icon={<AlertIcon />}>
                Notifications
            </NavItemRoute>
    </div>)
}
export default SettingsMenu;