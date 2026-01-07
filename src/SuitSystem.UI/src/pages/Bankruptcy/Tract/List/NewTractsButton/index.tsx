import { Menu, MenuButton, MenuList, MenuPopover, MenuTrigger, Tooltip } from '@fluentui/react-components';
import { AddIcon } from '../../../../../components/icons';
import NewTractMenuList from './NewTractMenuList';

/**
 *  NewPropertyAccountButton is very similar to NewTractsButton
 *  The UX for these two buttons should be consistent.
 *  If you make changes to one, consider making similar changes to the other.
 * @returns
 */
const NewTractsButton = () => {
    return (
        <>
            <Menu>
                <MenuTrigger disableButtonEnhancement>
                    <Tooltip content="Create New Tract" relationship="label">
                        <MenuButton icon={<AddIcon />} appearance="subtle" />
                    </Tooltip>
                </MenuTrigger>
                <MenuPopover>
                    <MenuList>
                        <NewTractMenuList />
                    </MenuList>
                </MenuPopover>
            </Menu>
        </>
    );
};
export default NewTractsButton;
