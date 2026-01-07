import {
    MenuItem,
    Spinner,
    ToolbarButton,
    Tooltip
} from '@fluentui/react-components';
import { DownloadIcon } from '../../icons/DownloadIcon';

export interface IDownloadButtonProps {
    onClick: () => Promise<void>;
    tooltip?: string;
    isLoading?: boolean;
    disabled?: boolean;
    type?: 'toolbar' | 'menu' | 'button';
}

export const DownloadButton = ({
    onClick,
    tooltip = 'Download',
    isLoading = false,
    disabled = false,
    type = 'toolbar'
}: IDownloadButtonProps) => {
    if (type === 'menu') {
        return (
            <>
                <MenuItem
                    aria-label="Download"
                    icon={<DownloadIcon />}
                    onClick={onClick}
                    disabled={disabled}
                >
                    Download Label
                </MenuItem>
            </>
        );
    }
    return (
        <>
            <Tooltip content={tooltip} relationship="label">
                <ToolbarButton
                    aria-label="Download"
                    icon={isLoading ? <Spinner size="extra-tiny" /> : <DownloadIcon />}
                    onClick={onClick}
                    disabled={disabled}
                />
            </Tooltip>
        </>
    );
};
