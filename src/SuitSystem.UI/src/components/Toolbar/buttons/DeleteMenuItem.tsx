import {
    Dialog,
    DialogTrigger,
    DialogSurface,
    DialogTitle,
    DialogBody,
    DialogActions,
    DialogContent,
    Button,
    MenuItem
} from '@fluentui/react-components';

export interface IDeleteMenuItemProps {
    handleDelete: () => void;
}

export const DeleteMenuItem = (props: IDeleteMenuItemProps) => {
    return (
        <Dialog>
            <DialogTrigger disableButtonEnhancement>
                <MenuItem>Delete</MenuItem>
            </DialogTrigger>
            <DialogSurface>
                <DialogBody>
                    <DialogTitle>Confirm Delete</DialogTitle>
                    <DialogContent>
                        Are you sure you want to delete?
                    </DialogContent>
                    <DialogActions>
                        <DialogTrigger disableButtonEnhancement>
                            <Button appearance="secondary">Cancel</Button>
                        </DialogTrigger>
                        <Button
                            appearance="primary"
                            onClick={props.handleDelete}
                        >
                            Confirm Delete
                        </Button>
                    </DialogActions>
                </DialogBody>
            </DialogSurface>
        </Dialog>
    );
};
