import { IComment } from '../../../../app/api/comments/interfaces';
import { casePanelStyles } from '../../../../pages/Bankruptcy/Case/Panels/CaseDetails';
import { Text } from '@fluentui/react-components';
import Markdown from '../ComentTextarea/Markdown';
interface IAlertTextProps {
    alert: IComment;
    noTextFormatting?: boolean;
}

export const AlertText = (props: IAlertTextProps) => {
    const styles = casePanelStyles();
    // If no text formatting is needed, return the alert text directly
    if (props.noTextFormatting) {
        return (
            <>
                <span className={styles.alert}>{props.alert.text}</span>
                <br />
            </>
        );
    }
    return (
        <>
            <span className={styles.alert}>
                <Markdown content={props.alert.text} />
            </span>
        </>
    );
};
