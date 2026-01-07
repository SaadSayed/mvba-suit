import { ReactNode, useState } from 'react';
import ControlledContextButton from './ControlledContextButton';

export interface ContextButtonProps {
    menuList: ReactNode;
    orientation?: 'vertical' | 'horizontal';
}

const ContextButton = ({
    menuList,
    orientation = 'horizontal'
}: ContextButtonProps) => {
    const [open, setOpen] = useState(false);

    return (
        <ControlledContextButton
            menuList={menuList}
            orientation={orientation}
            open={open}
            setOpen={setOpen}
        />
    );
};
export default ContextButton;
