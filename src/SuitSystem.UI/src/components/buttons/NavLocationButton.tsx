import { Link } from "react-router-dom";
import { AddIcon, NavigationTargetIcon, OpenIcon } from '../icons';
import Toolbar from '../Toolbar';
import { ToolbarButton, Tooltip } from '@fluentui/react-components';
import { ReactElement } from 'react';

const NavLocationButton = ({ to, tooltip, icon }: { to: string; tooltip?: string, icon?: ReactElement }) => {
    return (
        <Link to={to}>
            <Tooltip content={tooltip ?? 'New'} relationship="label">
                <ToolbarButton
                    appearance='subtle'
                    aria-label="Go to Location"
                    data-testid="go-to-location"
                    icon={icon ?? <OpenIcon />}
                />
            </Tooltip>
        </Link>
    );
};
export default NavLocationButton;
