import { AlertFilled, CommentFilled } from '@fluentui/react-icons';
import { IComment } from '../../../../app/api/comments/interfaces';
import { AlertText } from './AlertText';
import { makeStyles, Text } from '@fluentui/react-components';
import { useCommentStyles } from '../ComentTextarea';
import { casePanelStyles } from '../../../../pages/Bankruptcy/Case/Panels/CaseDetails';
import Markdown from '../ComentTextarea/Markdown';

interface IOwnProps {
    comments: IComment[];
    alerts: IComment[];
    maxComments: number;
    noTextFormatting?: boolean; // Optional prop to control text formatting
}

const useStyles = makeStyles({
    container: {
        display: 'flex',
        gap: '8px',
        verticalAlign: 'center',
        whiteSpace: 'pre-line',
        minLineHeight: '28px'
    },
    icon: {
        marginTop: '7px'
    },
});

const PrintAlerts = (props: IOwnProps) => {
    // only print the first three alerts
    const containerStyles = useStyles();
    const styles = useCommentStyles();
    return (
        <>
            {props.alerts.slice(0, props.maxComments).map((alert) => (
                <>
                    <div className={containerStyles.container}>
                        <div>
                            <AlertFilled className={styles.alertButton} />{' '}
                        </div>
                        <div>
                            <AlertText
                                key={alert.id}
                                alert={alert}
                                noTextFormatting={props.noTextFormatting}
                            />
                        </div>
                    </div>
                </>
            ))}
        </>
    );
};

const PrintComments = (props: IOwnProps) => {
    const styles = useCommentStyles();
    const containerStyles = useStyles();
    const panelStyles = casePanelStyles();
    // only print a maximum of three comments and alerts in total.
    const numAlerts = props.alerts.length;
    const numComments = props.comments.length;
    const maxComments = props.maxComments - numAlerts;
    if (maxComments <= 0) {
        return <></>; // No comments to display
    }
    if (props.noTextFormatting) {
        return (
            <>
                {props.comments.slice(0, maxComments).map((comment) => (
                    <>
                        <span key={comment.id}>{comment.text}</span>
                    </>
                ))}
            </>
        );
    }

    return (
        <>
            {props.comments.slice(0, maxComments).map((comment) => (
                <>
                    <div className={containerStyles.container}>
                        <div>
                            <CommentFilled className={styles.commentButton} />
                        </div>
                        <div>
                            <Markdown content={comment.text} />
                        </div>
                    </div>
                </>
            ))}
        </>
    );
};

const PrintCommentsAndAlerts = (props: IOwnProps) => {
    return (
        <div>
            <PrintAlerts {...props} />
            <PrintComments {...props} />
        </div>
    );
};

export default PrintCommentsAndAlerts;
