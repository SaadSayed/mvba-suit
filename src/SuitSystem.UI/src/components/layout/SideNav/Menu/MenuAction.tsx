import { MenuItem } from '@fluentui/react-components';
import { DetailedHTMLProps, HTMLAttributes } from 'react';
import { Link } from "react-router-dom";

interface IMenuLinkProps {
    onClick?: () => void;
    icon?: Pick<
        DetailedHTMLProps<HTMLAttributes<HTMLSpanElement>, HTMLSpanElement>,
        'key' | keyof HTMLAttributes<HTMLSpanElement>
    >;
    id?: string;
    children: React.ReactNode;
}

const MenuAction = ({ onClick, icon, id, children }: IMenuLinkProps) => {
    return (
        <>
            <MenuItem icon={icon} id={id} key={id} onClick={onClick}>
                {children}
            </MenuItem>
        </>
    );
};
export default MenuAction;
