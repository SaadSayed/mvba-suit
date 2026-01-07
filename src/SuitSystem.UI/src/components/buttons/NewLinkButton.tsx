import { Link } from "react-router-dom";
import { AddIcon } from '../icons';
import Toolbar from '../Toolbar';
import { ToolbarButton, Tooltip } from '@fluentui/react-components';

const NewLinkButton = ({ to, tooltip }: { to: string; tooltip?: string }) => {
    return (
        <Link to={to}>
            <Tooltip content={tooltip ?? 'New'} relationship="label">
                <ToolbarButton
                    aria-label="New"
                    data-testid="New"
                    icon={<AddIcon />}
                />
            </Tooltip>
        </Link>
    );
};
export default NewLinkButton;
