import {
    Button,
    Menu,
    MenuTrigger,
    MenuList,
    MenuPopover
} from '@fluentui/react-components';
import { AddCircleIcon } from '../../../components/icons';
import React from 'react';

interface ICreateNewButtonProps {
    menuList: React.ReactNode;
}

export const CreateNewButton = (props: ICreateNewButtonProps) => {
    return (
        <Menu>
            <MenuTrigger disableButtonEnhancement>
                <Button icon={<AddCircleIcon />}>Create New</Button>
            </MenuTrigger>

            <MenuPopover>
                <MenuList>
                  {props.menuList}
                </MenuList>
            </MenuPopover>
        </Menu>
    );
};
