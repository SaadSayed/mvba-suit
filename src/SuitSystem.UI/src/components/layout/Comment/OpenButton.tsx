import {
    makeStyles,
    tokens,
    ToolbarButton,
    Tooltip,
    useRestoreFocusTarget
} from '@fluentui/react-components';
import { CommentLeftIcon, CommentRightIcon } from '../../icons';

interface IOwnProps {
    setIsCommentOpen: (open: boolean) => void;
    isCommentOpen: boolean;
}

const useStyles = makeStyles({
    icon: {

   
    }
});

const OpenButton = (props: IOwnProps) => {
    const restoreFocusTargetAttributes = useRestoreFocusTarget();
    const styles = useStyles();
    return (
        <>
            <Tooltip content={props.isCommentOpen ? 'Close Comments' : 'Open Comments'} relationship="label">
                <ToolbarButton
                    icon={
                        props.isCommentOpen ? (
                            <CommentLeftIcon className={styles.icon} />
                        ) : (
                           
                             <CommentRightIcon className={styles.icon} />
                        )
                    }
                    {...restoreFocusTargetAttributes}
                    appearance="subtle"
                    onClick={() => props.setIsCommentOpen(!props.isCommentOpen)}
                />
            </Tooltip>
        </>
    );
};
export default OpenButton;
