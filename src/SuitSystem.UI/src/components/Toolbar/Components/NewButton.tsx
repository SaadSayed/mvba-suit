import { Spinner, ToolbarButton, Tooltip } from '@fluentui/react-components';
import { AddIcon } from '../../icons';
import { ICommonToolbarProps } from './interfaces';

interface INewButtonProps extends ICommonToolbarProps {}

export const NewButton = ({
    onClick,
    tooltip = 'New',
    isLoading = false,
    disabled = false,
    icon = <AddIcon />
}: INewButtonProps) => {
    return (
        <>
            <Tooltip content={tooltip} relationship="label">
                <ToolbarButton
                    aria-label="New"
                    data-testid="New"
                    icon={isLoading ? <Spinner size="extra-tiny" /> : icon}
                    onClick={onClick}
                    disabled={disabled}
                />
            </Tooltip>
        </>
    );
};
