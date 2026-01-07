import {
    Button,
    Menu,
    MenuList,
    MenuPopover,
    MenuTrigger,
    Tooltip
} from '@fluentui/react-components';
import { MoreHorizontalIcon, MoreVerticalIcon } from '../icons';
import { ContextButtonProps } from './ContextButton';

export interface ControlledContextButtonProps extends ContextButtonProps {
    open: boolean;
    setOpen: (open: boolean) => void;
}

const ContextButton = ({
    menuList,
    orientation = 'horizontal',
    open,
    setOpen
}: ControlledContextButtonProps) => {
    return (
        <>
            <Menu open={open} onOpenChange={() => setOpen(!open)} hasIcons>
                <MenuTrigger>
                    <Tooltip
                        content="More options"
                        relationship="label"
                    >
                        <Button
                            appearance="subtle"
                            aria-label="more"
                            data-testid="context-button"
                            icon={
                                orientation === 'horizontal' ? (
                                    <MoreHorizontalIcon />
                                ) : (
                                    <MoreVerticalIcon />
                                )
                            }
                        />
                    </Tooltip>
                </MenuTrigger>

                <MenuPopover>
                    <MenuList>{menuList}</MenuList>
                </MenuPopover>
            </Menu>
        </>
    );
};
export default ContextButton;
