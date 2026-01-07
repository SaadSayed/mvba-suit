import {
    Button,
    makeStyles,
    MenuItem,
    tokens,
    ToolbarButton,
    Tooltip
} from '@fluentui/react-components';
import { DeleteFilled, DeleteRegular, bundleIcon } from '@fluentui/react-icons';
import { useNavigate } from 'react-router-dom';
import { confirmDelete } from '../../Dialog/ConfirmDialog/utils';

export interface IDeleteMenuItemProps {
    onClick: () => Promise<void>;
    tooltip?: string;
    title?: string;
    subtitle?: string;
    cancelText?: string;
    confirmText?: string;
    disabled?: boolean;
    to?: string;
    type?: 'toolbar' | 'menu' | 'button';
}

export const useDeleteStyles = makeStyles({
    icon: {
        color: tokens.colorPaletteRedBorder2,
        ':hover': {
            color: tokens.colorPaletteRedBorder2
        }
    }
});

export const DeleteButton = ({
    onClick,
    tooltip = 'Delete',
    title = 'Confirm Delete',
    subtitle = 'Are you sure you want to delete?',
    cancelText = 'Cancel',
    confirmText = 'Confirm Delete',
    disabled = false,
    type = 'toolbar',
    to
}: IDeleteMenuItemProps) => {
    const navigate = useNavigate();
    const styles = useDeleteStyles();
    const handleConfirm = async () => {
        await onClick();
        if (to) {
            navigate(to);
        }
    };

    const handleDelete = () => {
        confirmDelete({
            title,
            subtitle,
            cancelText,
            confirmText,
            type: 'danger',
            onConfirm: handleConfirm
        });
    };
    const DeleteIcon = bundleIcon(DeleteFilled, DeleteRegular);
    if (type === 'menu') {
        return (
            <MenuItem
                icon={<DeleteIcon className={disabled ? '' : styles.icon} />}
                onClick={handleDelete}
                disabled={disabled}
            >
                {tooltip}
            </MenuItem>
        );
    } else if (type === 'button') {
        return (
            <Button
                icon={
                    <DeleteIcon
                        className={disabled ? undefined : styles.icon}
                    />
                }
                onClick={handleDelete}
                disabled={disabled}
            >
                {tooltip}
            </Button>
        );
    }
    return (
        <>
            <Tooltip content={tooltip} relationship="label">
                <ToolbarButton
                    aria-label="Delete"
                    icon={
                        <DeleteIcon
                            className={disabled ? undefined : styles.icon}
                        />
                    }
                    disabled={disabled}
                    onClick={handleDelete}
                />
            </Tooltip>
        </>
    );
};
