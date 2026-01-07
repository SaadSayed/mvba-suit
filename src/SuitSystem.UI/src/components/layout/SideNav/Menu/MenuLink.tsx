import { MenuItem } from '@fluentui/react-components';
import { DetailedHTMLProps, HTMLAttributes } from 'react';
import { Link } from "react-router-dom";

interface IMenuLinkProps {
    to: string;
    icon?: Pick<
        DetailedHTMLProps<HTMLAttributes<HTMLSpanElement>, HTMLSpanElement>,
        'key' | keyof HTMLAttributes<HTMLSpanElement>
    >;
    id?: string;
    children: React.ReactNode;
    disabled?: boolean;
}

const MenuLink = ({ to, icon, id, children, disabled=false }: IMenuLinkProps) => {
    return (
        <>
            <Link to={to}>
                <MenuItem icon={icon} id={id} key={to} disabled={disabled}>
                    {children}
                </MenuItem>
            </Link>
        </>
    );
};
export default MenuLink;
