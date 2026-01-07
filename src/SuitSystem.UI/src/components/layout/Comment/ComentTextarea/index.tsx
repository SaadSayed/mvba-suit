import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../app/stores/store';
import { ICommentConfig } from '../../SideNav/PageWithPanelScroll';
import {
    Button,
    InfoLabel,
    makeStyles,
    Spinner,
    Textarea,
    tokens,
    ToolbarButton,
    ToolbarDivider,
    Tooltip,
} from '@fluentui/react-components';
import { SendIcon } from '../../../icons';
import { useState } from 'react';
import {
    ICreateRequest,
    IUpdateRequest
} from '../../../../app/stores/commentStore/interfaces';
import { APIToCommentType } from '../../../../app/api/comments/transforms';
import { useLocation, useParams } from "react-router-dom";
import { CloseIcon } from '../../../icons/CloseIcon';
import { calculateRows, MAX_VERTICAL_WIDTH_TEXTAREA } from '../../../Form/TextArea/Form';
import useWindowDimensions from '../../../../hooks/useWindowDimensions';
import { CommentType, IComment } from '../../../../app/api/comments/interfaces';
import {
    AlertFilled,
    AlertRegular,
    CommentFilled,
    CommentRegular,
    TextBoldRegular,
    TextItalicRegular
} from '@fluentui/react-icons';
import { capitalizeFirstLetter } from '../../../../app/utilities/text/capitalizeFirstLetter';
import { useKeyPress } from '../../../../app/utilities/keyPress/useKeyDown';
import { KeyboardKey } from '../../../../app/utilities/keyPress/keyboardKey';

interface ICommentTextAreaProps {
    // The config can be used to determine how the comment should be created
    config: ICommentConfig; // <-- future proofing
    onSave: (
        data: ICreateRequest | IUpdateRequest
    ) => Promise<IComment | undefined>;
    saveText: string;
    comment?: IComment; // <-- for editing existing comments
    editToggle?: () => void; // <-- for toggling edit mode
}

export const useCommentStyles = makeStyles({
    container: {
        display: 'flex',
        alignItems: 'right'
    },
    buttonContainer: {
        paddingTop: '24px',
        display: 'flex'
    },
    left: {
        float: 'left'
    },
    right: {
        float: 'right',
        overflow: 'auto'
    },
    commentButton: {
        color: tokens.colorBrandBackground,
        ':hover': {
            color: tokens.colorBrandBackground
        },
        active: {
            color: tokens.colorBrandBackground
        }
    },
    alertButton: {
        color: tokens.colorPaletteRedBorder2,
        ':hover': {
            color: tokens.colorPaletteRedBorder2
        },
        active: {
            color: tokens.colorPaletteRedBorder2
        }
    }
});

const CommentTextarea = (props: ICommentTextAreaProps) => {
    const { systemStore, layoutStore } = useStore();
    const [hasFocus, setHasFocus] = useState(false);
    const [isSubmitting, setIsSubmitting] = useState(false);
    const [cur, setCur] = useState(0);
    const [rows, setRows] = useState<number>(5);
    const [type, setType] = useState<CommentType>(
        props.comment ? props.comment.type : 'alert'
    );
    const { width } = useWindowDimensions();
    const commentType = [];
    if (props.comment) {
        commentType.push(props.comment.type);
    }

    const [text, setText] = useState<string>(
        props.comment ? props.comment.text : ''
    );
    const location = useLocation();
    const { id } = useParams<{ id: string }>();
    const styles = useCommentStyles();

    const handleSaveComment = async () => {
        if (text.trim() === '') {
            return;
        }
        setIsSubmitting(true);
        if (props.comment) {
            // Editing an existing comment
            const request: IUpdateRequest = {
                text: text,
                type: APIToCommentType(type),
                id: props.comment.id
            };
            await props.onSave(request);
            setText('');
            if (props.editToggle) props.editToggle();
            return;
        } else {
            /**
             * The config can be used to determine how the comment should be created
             * For now, we will just use the text and type from the checked values
             * and the path from the location.
             * In the future, we can add more properties to the request based on the config.
             */
            const request: ICreateRequest = {
                text: text,
                type: APIToCommentType(type),
                path: location.pathname,
                domainId: id || ''
            };
            await props.onSave(request);
            setIsSubmitting(false);
            setText('');

        }
    };

    const handleUpdateText = (e: React.ChangeEvent<HTMLTextAreaElement>) => {
        setCur(e.target.selectionStart);
        setText(e.target.value);
        const newRows = calculateRows(e.target.value, width);
        setCur(e.target.selectionStart);
        setRows(newRows);
    };

    const handleBlur = (e: React.ChangeEvent<HTMLTextAreaElement>) => {
        setCur(e.target.selectionStart);
        systemStore.setDisableNavigation(false);
        setHasFocus(false);
    };

    const handleFocus = () => {
        systemStore.setDisableNavigation(true);
        setHasFocus(true);
    };

    const handleOptionChange = (markdown: string, moveCursor?: number) => {
        // Check to see if the user has selected text
        const start = Math.min(
            cur,
            (document.querySelector('textarea') as HTMLTextAreaElement)
                .selectionStart
        );
        const end = Math.max(
            cur,
            (document.querySelector('textarea') as HTMLTextAreaElement)
                .selectionEnd
        );
        if (start !== end) {
            const selectedText = text.slice(start, end);
            const truncatedMarkdown = markdown.slice(0, moveCursor);
            const newText =
                text.slice(0, start) +
                truncatedMarkdown +
                selectedText +
                truncatedMarkdown +
                text.slice(end);
            setText(newText);
        } else {
            setText(text.slice(0, cur) + markdown + text.slice(cur));
            if (moveCursor) {
                const newPos = cur + moveCursor;
                setTimeout(() => {
                    const textArea = document.querySelector(
                        'textarea'
                    ) as HTMLTextAreaElement;
                    textArea.selectionStart = newPos;
                    textArea.selectionEnd = newPos;
                    textArea.focus();
                    setCur(newPos);
                }, 0);
            }
        }
    };

    const handleBoldClick = () => {
        handleOptionChange('****', 2);
    };

    const handleItalicClick = () => {
        handleOptionChange('**', 1);
    };

    useKeyPress(
        () => {
            if (hasFocus) {
                handleBoldClick();
            }
        },
        [KeyboardKey.b],
        hasFocus,
        true
    );

    useKeyPress(
        () => {
            if (hasFocus) {
                handleItalicClick();
            }
        },
        [KeyboardKey.i],
        hasFocus,
        true
    );

    return (
        <>
            <div className={styles.buttonContainer}>
                <Tooltip
                    content={'Mark message as an alert'}
                    relationship="label"
                >
                    <ToolbarButton
                        appearance="subtle"
                        icon={
                            type === 'alert' ? (
                                <AlertFilled className={styles.alertButton} />
                            ) : (
                                <AlertRegular className={styles.alertButton} />
                            )
                        }
                        name={'commentType'}
                        onClick={() => setType('alert')}
                        value={'alert'}
                    />
                </Tooltip>
                <Tooltip
                    content={'Mark message as a comment'}
                    relationship="label"
                >
                    <ToolbarButton
                        appearance="subtle"
                        icon={
                            type === 'comment' ? (
                                <CommentFilled
                                    className={styles.commentButton}
                                />
                            ) : (
                                <CommentRegular
                                    className={styles.commentButton}
                                />
                            )
                        }
                        onClick={() => setType('comment')}
                        name={'commentType'}
                        value={'comment'}
                    />
                </Tooltip>
                <ToolbarDivider />
                <Tooltip
                    content={'Makes selected text bold'}
                    relationship="label"
                >
                    <ToolbarButton
                        onClick={handleBoldClick}
                        appearance="subtle"
                        icon={<TextBoldRegular />}
                    />
                </Tooltip>

                <Tooltip
                    content={'Makes selected text italic'}
                    relationship="label"
                >
                    <ToolbarButton
                        onClick={handleItalicClick}
                        icon={<TextItalicRegular />}
                    />
                </Tooltip>
            </div>
            <div className={styles.container}>
                <Textarea
                    placeholder="Type a message to create a comment or alert..."
                    style={{
                        width: '100%',
                        maxWidth: MAX_VERTICAL_WIDTH_TEXTAREA,
                        color: tokens.colorPaletteRedForeground1
                    }}
                    onBlur={handleBlur}
                    onFocus={handleFocus}
                    value={text}     
                    size={layoutStore.fontSize}     
                    onChange={handleUpdateText}
                    rows={rows}
                />
            </div>
            <div
                style={{
                    height: '22px'
                }}
            >
                {type === 'alert' && text.length > 0 && (
                    <>
                        <InfoLabel
                            size="small"
                            info={
                                <>
                                    Alerts will be displayed prominently in
                                    <span
                                        style={{
                                            color: tokens.colorPaletteRedForeground1,
                                            fontWeight: 'bold'
                                        }}
                                    >
                                        {' '}
                                        red{' '}
                                    </span>
                                    text across the bankruptcy case to increase
                                    visibility.
                                </>
                            }
                        >
                            This message is marked as an{' '}
                            <span
                                style={{
                                    color: tokens.colorPaletteRedForeground1,
                                    fontWeight: 'bold'
                                }}
                            >
                                alert
                            </span>
                            .
                        </InfoLabel>
                    </>
                )}
                {type === 'comment' && text.length > 0 && (
                    <>
                        <InfoLabel
                            size="small"
                            info={
                                'Comments are for general notes. Use an alert for messages that need to be displayed more prominently.'
                            }
                        >
                            This message is marked as a comment.
                        </InfoLabel>
                    </>
                )}
            </div>
            <div
                style={{
                    display: 'flex',
                    gap: '8px'
                }}
            >
                <Button
                    appearance={props.config?.isFullPage ? 'primary' : 'subtle'}
                    icon={isSubmitting ? <Spinner size="extra-tiny" /> : <SendIcon />}
                    onClick={handleSaveComment}
                
                    disabled={text.trim() === '' || isSubmitting}
                >
                    {props.saveText} {capitalizeFirstLetter(type)}
                </Button>
                {props.editToggle && (
                    <>
                        <Button
                            appearance="outline"
                            icon={<CloseIcon />}
                            onClick={props.editToggle}
                        >
                            Cancel
                        </Button>
                    </>
                )}
            </div>
        </>
    );
};
export default observer(CommentTextarea);
