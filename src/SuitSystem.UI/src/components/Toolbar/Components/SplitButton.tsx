import { Spinner, ToolbarButton, Tooltip } from '@fluentui/react-components';

import { ReactElement, ReactNode } from 'react';
import { FluentIcon } from '@fluentui/react-icons';
import { MergeIcon, SplitIcon } from '../../icons';
import { ICommonToolbarProps } from './interfaces';

interface ISplitButtonProps extends ICommonToolbarProps {
}

export const SplitButton = ({
    onClick,
    tooltip = 'Split',
    isLoading = false,
    disabled = false,
    icon=<SplitIcon />

}: ISplitButtonProps ) => {
    return (
        <>
            <Tooltip content={tooltip} relationship="label">
                <ToolbarButton
                    aria-label="Split"
                    data-testid='Split'
                    icon={isLoading? <Spinner size="extra-tiny" /> : icon}
                    onClick={onClick}
                    disabled={disabled}
                />
            </Tooltip>
        </>
    );
};
