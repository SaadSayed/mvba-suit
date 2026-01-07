import React from 'react';
import {
    Button,
    Dialog,
    DialogActions,
    DialogBody,
    DialogContent,
    DialogSurface,
    DialogTitle,
    DialogTrigger,
    makeStyles,
    Spinner,
    useId
} from '@fluentui/react-components';
interface IDialog {
    button: React.ReactElement;
    title: React.ReactNode | string;
    content: React.ReactNode;
    actions: React.ReactNode;
    id?: string;
    isLoading?: boolean;
}

const useStyles = makeStyles({
    container: {
        display: 'flex',
        flexDirection: 'column',
        rowGap: '10px',
       // height: '400px',
    },
    
});

const FluentDialog = ({
    button,
    title = <></>,
    content = <></>,
    actions = <></>,
    id = 'dialog-id',
    isLoading = false
}: IDialog) => {
    const idDialog = useId(id);
    const styles = useStyles();
    if (isLoading) {
        return <Spinner size="extra-tiny" />;
    }
    return (
        <Dialog
            aria-labelledby={`${idDialog}-title`}
            aria-describedby={`${idDialog}-content`} 
        >
            <DialogTrigger disableButtonEnhancement>{button}</DialogTrigger>
            <DialogSurface
            >
                <DialogBody
                >
                    <DialogTitle>{title}</DialogTitle>
                    <DialogContent className={styles.container}>
                        {content}
                    </DialogContent>
                </DialogBody>
                <DialogActions>
                    {actions}
                </DialogActions>
            </DialogSurface>
        </Dialog>
    );
};
export default FluentDialog;
