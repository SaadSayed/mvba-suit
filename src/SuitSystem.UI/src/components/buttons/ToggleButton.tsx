import {
    ToggleButton as FluentToggle,
    Tooltip
} from '@fluentui/react-components';
import { ToggleRightIcon } from '../icons/ToggleRightIcon';
import { ToggleLeftIcon } from '../icons/ToggleLeftIcon';
import React from 'react';
import { CheckboxCheckedIcon, CheckboxUncheckedIcon } from '../icons';

interface IToggleButtonProps {
    onClick: () => void;
    checked: boolean;
    type?: 'check' | 'toggle';
    tooltip?: string;
}

const ToggleButton = ({
    onClick,
    checked,
    type = 'check',
    tooltip
}: IToggleButtonProps) => {
    const UncheckedIcon = () =>
        type === 'toggle' ? <ToggleLeftIcon /> : <CheckboxUncheckedIcon />;
    const CheckedIcon = () =>
        type === 'toggle' ? <ToggleRightIcon /> : <CheckboxCheckedIcon />;

    if (tooltip && tooltip.length > 0) {
        return (
            <>
                <Tooltip content={tooltip} relationship="label">
                    <FluentToggle
                        checked={checked}
                        onClick={onClick}
                        icon={checked ? <CheckedIcon /> : <UncheckedIcon />}
                        //style={{ maxWidth: '50px'}}
                        appearance={'transparent'}
                    ></FluentToggle>
                </Tooltip>
            </>
        );
    } else {
        return (
            <>
                <FluentToggle
                    checked={checked}
                    onClick={onClick}
                    icon={checked ? <CheckedIcon /> : <UncheckedIcon />}
                    //style={{ maxWidth: '50px'}}
                    appearance={'transparent'}
                ></FluentToggle>
            </>
        );
    }
};
export default ToggleButton;
