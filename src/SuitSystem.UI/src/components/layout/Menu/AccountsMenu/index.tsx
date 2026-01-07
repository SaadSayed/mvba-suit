import { Menu, MenuButton, MenuList, MenuPopover, MenuTrigger } from '@fluentui/react-components';
import AccountMenuList from './AccountMenuList';

const AccountsMenu = () => {
    return (
        <>
            <Menu>
                <MenuTrigger disableButtonEnhancement>
                    <MenuButton appearance="subtle">
                        Accounts
                    </MenuButton>
                </MenuTrigger>

                <MenuPopover>
                    <MenuList>
                        <AccountMenuList  />
                    </MenuList>
                </MenuPopover>
            </Menu>
        </>
    );
};

export default AccountsMenu;
