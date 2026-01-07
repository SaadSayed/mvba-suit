import { MenuItem } from '@fluentui/react-components';
import { DetailedHTMLProps, HTMLAttributes } from 'react';
import { useStyles } from './styles';
import { Link, useLocation, useMatch } from "react-router-dom";
import { useStore } from '../../../../app/stores/store';

interface IOwnProps {
    to: string;
    resetTitle?: boolean;
    isSelected?: boolean;
    icon?: Pick<
        DetailedHTMLProps<HTMLAttributes<HTMLSpanElement>, HTMLSpanElement>,
        'key'
    >;
    id?: string;
    children: React.ReactNode;
    menu?: boolean;
}

const NaveItemRoute = ({
    isSelected,
    to,
    icon,
    id,
    children,
    menu = false,
    resetTitle = false
}: IOwnProps) => {
    const { layoutStore } = useStore();
    const location = useLocation();
    const { pathname } = location;
    const styles = useStyles();
    const match = pathname.includes(to);
    const isActive = isSelected !== undefined ? isSelected : Boolean(match);

    const routeChange = () => {
        if (to === pathname) {
            return;
        }
    };
    return (
        <>
            <Link to={to}>
                <MenuItem
                    className={
                        isActive
                            ? styles.selected
                            : menu
                              ? styles.menuNotSelected
                              : styles.notSelected
                    }
                    icon={icon}
                    id={id}
                    key={to}
                >
                    <div onClick={routeChange}>{children}</div>
                </MenuItem>
            </Link>
        </>
    );
};
export default NaveItemRoute;
