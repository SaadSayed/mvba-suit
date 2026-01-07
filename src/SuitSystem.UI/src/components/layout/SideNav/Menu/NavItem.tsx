import { MenuItem } from '@fluentui/react-components';
import { DetailedHTMLProps, HTMLAttributes } from 'react';
import { useStyles } from './styles';

interface IOwnProps {
    onClick?: () => void;
    isSelected?: boolean;
    icon?: Pick<
        DetailedHTMLProps<HTMLAttributes<HTMLSpanElement>, HTMLSpanElement>,
        'key'
    >;
    children: React.ReactNode;
}

const NavItem = ({ isSelected, onClick, icon, children }: IOwnProps) => {
    const styles = useStyles();
    return (
        <>
            <MenuItem
                className={isSelected ? styles.selected : styles.notSelected}
                onClick={onClick}
                icon={icon}
            >
                {children}
            </MenuItem>
        </>
    );
};
export default NavItem;
