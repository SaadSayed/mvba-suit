import { Button, Menu, MenuTrigger, MenuList, MenuPopover } from '@fluentui/react-components';
import { HoldsRoutePath } from '../Holds/routes';
import { AddCircleIcon } from '../../../../components/icons';
import NaveItemRoute from '../../../../components/layout/SideNav/Menu/NavItemRoute';

export const CreateNewButton = () => (
    <Menu>
        <MenuTrigger disableButtonEnhancement>
            <Button icon={<AddCircleIcon />}>Create New</Button>
        </MenuTrigger>

        <MenuPopover>
            <MenuList>
                <NaveItemRoute to={HoldsRoutePath.NewHold}>
                    Hold
                </NaveItemRoute>
            </MenuList>
        </MenuPopover>
    </Menu>
);
