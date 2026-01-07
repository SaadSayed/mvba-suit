import {
    Dialog,
    DialogTrigger,
    DialogSurface,
    DialogTitle,
    DialogBody,
    DialogActions,
    DialogContent,
    Button,
    MenuItem,
} from '@fluentui/react-components';
import { DeleteFilled, DeleteRegular, bundleIcon } from '@fluentui/react-icons';
import { useNavigate } from "react-router-dom";

export interface IDeleteMenuItemProps {
    onClick: () => void;
    tooltip?: string;
    title?: string;
    subtitle?: string;
    cancelText?: string;
    confirmText?: string;
    disabled?: boolean;
    to?: string;
}

export const NavDelete = ({
    onClick,
    tooltip = 'Delete',
    title = 'Confirm Delete',
    subtitle = 'Are you sure you want to delete?',
    cancelText = 'Cancel',
    confirmText = 'Confirm Delete',
    disabled=false,
    to
}: IDeleteMenuItemProps) => {
    const  navigate  = useNavigate();
    const handleDelete = () => {
        onClick();
        if (to) {
            navigate(to);
        }
    }
    const DeleteIcon = bundleIcon(DeleteFilled, DeleteRegular);
  
    return (
        <Dialog modalType="alert">
            <DialogTrigger disableButtonEnhancement>
                <MenuItem icon={<DeleteIcon/>}> 
                    Delete
                </MenuItem>
            </DialogTrigger>
            <DialogSurface>
                <DialogBody>
                    <DialogTitle>{title}</DialogTitle>
                    <DialogContent>{subtitle}</DialogContent>
                    <DialogActions>
                        <DialogTrigger disableButtonEnhancement>
                            <Button appearance="secondary">{cancelText}</Button>
                        </DialogTrigger>
                        <Button appearance="primary" onClick={handleDelete}>
                            {confirmText}
                        </Button>
                    </DialogActions>
                </DialogBody>
            </DialogSurface>
        </Dialog>
    );
};
