import { Menu, MenuButton, MenuList, MenuPopover, MenuTrigger } from '@fluentui/react-components';
import ReportsMenuList from './ReportsMenuList';

const ReportsMenu = () => {
    return (
        <>
            <Menu>
                <MenuTrigger disableButtonEnhancement>
                    <MenuButton id="lnkReports" appearance="subtle">
                        Reports
                    </MenuButton>
                </MenuTrigger>

                <MenuPopover>
                    <MenuList>
                        <ReportsMenuList />
                    </MenuList>
                </MenuPopover>
            </Menu>
        </>
    );
};
export default ReportsMenu;
