import { Spinner, ToolbarButton, Tooltip } from '@fluentui/react-components';
import { MergeIcon } from '../../icons';
import { ICommonToolbarProps } from './interfaces';

interface ICommonToolbarButtonProps extends ICommonToolbarProps {
    text?: string;
    appearance?: "primary" | "subtle" | "transparent"
}

export const CommonToolbarButton = ({
    onClick,
    tooltip = 'Merge',
    isLoading = false,
    disabled = false,
    icon = <MergeIcon />, // TODO: Figure out what uses the default icon here
    text = '',
    appearance = 'subtle'
}: ICommonToolbarButtonProps) => {
    return (
        <>
            <Tooltip content={tooltip} relationship="label">
                <ToolbarButton
                    aria-label={tooltip}
                    data-testid={tooltip}
                    icon={isLoading ? <Spinner size="extra-tiny" /> : icon}
                    onClick={onClick}
                    disabled={disabled}
                    appearance={appearance}
                >
                    {text}
                </ToolbarButton>
            </Tooltip>
        </>
    );
};
