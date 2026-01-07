import { Spinner, ToolbarButton, Tooltip } from '@fluentui/react-components';
import { AddIcon } from '../../icons';
import { ReactElement, ReactNode } from 'react';
import { FluentIcon } from '@fluentui/react-icons';
import { Link } from "react-router-dom";

interface INewButtonProps {
    to: string;
    tooltip?: string;
    isLoading?: boolean;
    disabled?: boolean;
    icon?: ReactElement<FluentIcon>;
    hasPermission?: boolean;
}

export const NewNavButton = ({
    to,
    tooltip = 'New',
    isLoading = false,
    disabled = false,
    icon = <AddIcon />,
    hasPermission = true
}: INewButtonProps) => {
    if (!hasPermission) {
        return <></>;
    }

    return (
        <>
            <Tooltip content={tooltip} relationship="label">
                <Link to={to}>
                    <ToolbarButton
                        aria-label="New"
                        data-testid="New"
                        icon={isLoading ? <Spinner size="extra-tiny" /> : icon}
                        disabled={disabled}
                    />
                </Link>
            </Tooltip>
        </>
    );
};
