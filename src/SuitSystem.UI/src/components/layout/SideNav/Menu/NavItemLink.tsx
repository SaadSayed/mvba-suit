import { MenuItem, MenuItemLink } from '@fluentui/react-components';
import { DetailedHTMLProps, HTMLAttributes } from 'react';
import { useStyles } from './styles';

interface IOwnProps {
    href: string;
    isSelected?: boolean;
    icon?: Pick<
        DetailedHTMLProps<HTMLAttributes<HTMLSpanElement>, HTMLSpanElement>,
        'key'
    >;
    children: React.ReactNode;
}

const NavItemLink = ({ isSelected, href, icon, children }: IOwnProps) => {
    const styles = useStyles();
    return (
        <>
            <MenuItemLink
                className={isSelected ? styles.selected : styles.notSelected}
                href={href}
                icon={icon}
            >
                {children}
            </MenuItemLink>
        </>
    );
};
export default NavItemLink;
