
import {
    Button,
    Dialog,
    DialogActions,
    DialogBody,
    DialogContent,
    DialogSurface,
    DialogTitle,
    DialogTrigger
} from '@fluentui/react-components';

export type ConfirmDialogType = 'warning' | 'info' | 'error' | 'success' | 'danger';

export interface IDialogProps {
    title: string;
    subtitle: string;
    cancelText: string;
    confirmText: string;
    onCancel?: () => void;
    onConfirm: () => void;
    open?: boolean;
    type?: ConfirmDialogType;
}

export const Confirm = ({
    title,
    subtitle,
    cancelText,
    confirmText,
    onCancel,
    onConfirm,
    open,
    type = 'warning'
}: IDialogProps) => {

    return (
        <Dialog open={open} >
            <DialogSurface>
                <DialogBody>
                    <DialogTitle>{title}</DialogTitle>
                    <DialogContent>{subtitle}</DialogContent>
                    <DialogActions>
                        <DialogTrigger disableButtonEnhancement>
                            <Button appearance="secondary" onClick={onCancel}>
                                {cancelText}
                            </Button>
                        </DialogTrigger>
                        <Button appearance="primary" onClick={onConfirm}>
                            {confirmText}
                        </Button>
                    </DialogActions>
                </DialogBody>
            </DialogSurface>
        </Dialog>
    );
};
export default Confirm;
