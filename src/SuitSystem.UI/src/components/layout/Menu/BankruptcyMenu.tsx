import { observer } from 'mobx-react-lite';
import { Menu, MenuButton, MenuTrigger, MenuPopover, MenuList } from '@fluentui/react-components';
import BankruptcyMenuList from './BankruptcyMenuList';

const BankruptcyMenu = () => {
    return (
        <Menu>
            <MenuTrigger disableButtonEnhancement>
                <MenuButton id="lnkBankruptcies" appearance="subtle">
                    Bankruptcy
                </MenuButton>
            </MenuTrigger>

            <MenuPopover>
                <MenuList>
                    <BankruptcyMenuList  />
                </MenuList>
            </MenuPopover>
        </Menu>
    );
};
export default observer(BankruptcyMenu);
