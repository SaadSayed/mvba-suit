import { observer } from 'mobx-react-lite';
import { useStore } from '../../../app/stores/store';
import { IComment } from '../../../app/api/comments/interfaces';
import {
    Avatar,
    makeStyles,
    Popover,
    PopoverProps,
    PopoverSurface,
    PopoverTrigger,
    Subtitle2,
    Toolbar,
    ToolbarButton,
    Tooltip
} from '@fluentui/react-components';
import { Chat, ChatMessage, ChatMyMessage } from '@fluentui-contrib/react-chat';
import ContextButton from '../../ContextMenu/ContextButton';
import { useEffect, useRef, useState } from 'react';
import { EditIcon } from '../../icons';
import EditComment from './EditComment';
import { ICommentConfig } from '../SideNav/PageWithPanelScroll';
import { formatDate } from '../../../app/utilities/date/formatDate';
import { DeleteButton } from '../../Toolbar/Components/DeleteButton';
import { AlertIcon } from '../../icons/AlertIcon';
import { CommentIcon } from '../../icons/CommentIcon';
import { useCommentStyles } from './ComentTextarea';
import Markdown from './ComentTextarea/Markdown';

const useStyles = makeStyles({
    popover: {
        padding: '0px',
        backgroundColor: 'transparent'
    },
    toolbar: {
        position: 'relative',
        top: '20px'
    },
    messageHeader: {
        backgroundColor: 'transparent',
        fontWeight: 'bold',
        fontSize: '10px'
    },
    message: {
        whiteSpace: 'pre-line'
    }
});

interface IOwnProps {
    comment: IComment;
    commentConfig: ICommentConfig;
}

const ChatBubble = (props: IOwnProps) => {
    const { userStore, commentStore } = useStore();

    const [isEditing, setIsEditing] = useState(false);

    const styles = useStyles();
    const chatStyles = useCommentStyles();

    const handleEditToggle = () => {
        setIsEditing(!isEditing);
    };

    if (isEditing) {
        return (
            <EditComment
                config={props.commentConfig}
                comment={props.comment}
                editToggle={handleEditToggle}
            />
        );
    }

    const handleDelete = async () => {
        await commentStore.deleteComment(props.comment.id);
    };

    const Bubble = () => {
        if (props.comment.createdBy.id === userStore.userSettings?.loginName) {
            return (
                <>
                    <ChatMyMessage
                        decoration={
                            props.comment.type === 'alert'
                                ? 'urgent'
                                : undefined
                        }
                        statusMessage={
                            props.comment.type === 'alert' ? 'Alert' : undefined
                        }
                        statusIcon={
                            props.comment.type === 'alert' ? (
                                <AlertIcon className={chatStyles.alertButton} />
                            ) : (
                                <CommentIcon />
                            )
                        }
                    >
                        <span className={styles.messageHeader}>
                            {formatDate(props.comment.createdDate)}
                        </span>
                        <br />
                        <span className={styles.message}>
                            <Markdown content={props.comment.text} />
                        </span>
                    </ChatMyMessage>
                </>
            );
        }
        return (
            <>
                <ChatMessage
                    avatar={
                        <Tooltip
                            content={props.comment.createdBy.name}
                            relationship="label"
                        >
                            <Avatar name={props.comment.createdBy.name} />
                        </Tooltip>
                    }
                    decoration={
                        props.comment.type === 'alert' ? 'urgent' : undefined
                    }
                >
                    <span className={styles.messageHeader}>
                        {formatDate(props.comment.createdDate)}
                    </span>
                    <br />
                    <span className={styles.message}>
                        <Markdown content={props.comment.text} />
                    </span>
                </ChatMessage>
            </>
        );
    };

    return (
        <>
            <Popover openOnHover openOnContext>
                <PopoverTrigger disableButtonEnhancement>
                    <Bubble />
                </PopoverTrigger>
                <PopoverSurface className={styles.popover}>
                    <Tooltip content="Edit" relationship="label">
                        <Toolbar className={styles.toolbar}>
                            <ToolbarButton
                                appearance="subtle"
                                icon={<EditIcon />}
                                onClick={handleEditToggle}
                            />
                            <DeleteButton
                                subtitle={`Are you sure you want to delete the comment? This action cannot be undone.`}
                                onClick={handleDelete}
                            />
                        </Toolbar>
                    </Tooltip>
                </PopoverSurface>
            </Popover>
        </>
    );
};
export default observer(ChatBubble);
