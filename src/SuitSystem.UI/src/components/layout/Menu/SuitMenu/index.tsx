import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../app/stores/store';
import { Menu, MenuButton, MenuList, MenuPopover, MenuTrigger } from '@fluentui/react-components';
import SuitMenuList from './SuitMenuList';

const SuitMenu = () => {
    const { userStore } = useStore();
    const { effectiveUserPermissions } = userStore;

    return (
        <>
            <Menu>
                <MenuTrigger disableButtonEnhancement>
                    <MenuButton appearance="subtle">Case</MenuButton>
                </MenuTrigger>

                <MenuPopover>
                    <MenuList>
                        <SuitMenuList />
                    </MenuList>
                </MenuPopover>
            </Menu>
        </>
    );
};
export default observer(SuitMenu);
