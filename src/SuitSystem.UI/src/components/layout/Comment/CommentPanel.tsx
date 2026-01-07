import * as React from 'react';
import {
    DrawerBody,
    DrawerHeader,
    DrawerHeaderTitle,
    InlineDrawer,
    Button,
    makeStyles,
    tokens,
    InlineDrawerProps,
    mergeClasses,
    useRestoreFocusSource,
    useRestoreFocusTarget,
    ToggleButton,
    Input,
    Subtitle2,
    Text
} from '@fluentui/react-components';
import { Dismiss24Regular } from '@fluentui/react-icons';
import { useStore } from '../../../app/stores/store';
import { SampleChat } from './SampleChat';
import { useLocation } from "react-router-dom";
import { IComment } from '../../../app/api/comments/interfaces';
import CommentList from './CommentList';
import { ICommentConfig } from '../SideNav/PageWithPanelScroll';
import CreateComment from './CreateComment';
import { observer } from 'mobx-react-lite';
import { comment } from 'postcss';

const useStyles = makeStyles({
    root: {
        overflow: 'hidden',
        display: 'flex'
    },

    content: {
        flex: '1',
        overflow: 'auto',
        position: 'relative',
        overflowX: 'hidden'
    },

    flexColumn: {
        flexDirection: 'column'
    },
    drawwer: {
        height: '100%',
        backgroundColor: tokens.colorNeutralBackground2
    }
});

type DrawerInlineExampleProps = InlineDrawerProps & {
    setOpen: (open: boolean) => void;
    list?: IComment[];
    commentConfig: ICommentConfig;
};

const ChatPanel: React.FC<DrawerInlineExampleProps> = ({
    setOpen,
    list,
    size,
    commentConfig,
    ...props
}) => {
    const restoreFocusSourceAttributes = useRestoreFocusSource();
    const styles = useStyles();
    return (
        <InlineDrawer
            {...restoreFocusSourceAttributes}
            {...props}
            className={styles.drawwer}
            size={size}
        >
            <DrawerHeader>
                <DrawerHeaderTitle
                    action={
                        <Button
                            appearance="subtle"
                            aria-label="Close"
                            icon={<Dismiss24Regular />}
                            onClick={() => setOpen(false)}
                        />
                    }
                >
                    <Subtitle2>
                        {commentConfig.drawerTitle
                            ? commentConfig.drawerTitle
                            : 'Comments'}
                    </Subtitle2>
                </DrawerHeaderTitle>
            </DrawerHeader>
            <DrawerBody>
                <CommentList list={list || []} commentConfig={commentConfig} />
                <CreateComment config={commentConfig} />
            </DrawerBody>
        </InlineDrawer>
    );
};

interface ICommentPanelProps {
    children?: React.ReactNode;
    isOpen: boolean;
    setOpen: (open: boolean) => void;
    commentConfig: ICommentConfig;
}

function getSize(width: number) {
    if (width > 1920) {
        return 'large';
    } else if (width > 1280) {
        return 'medium';
    } else {
        return 'small';
    }
}

interface IFullPanelProps {
    list: IComment[];
    commentConfig: ICommentConfig;
}
const FullPanel = (props: IFullPanelProps) => {
    return (
        <div
            style={{
                width: '100%',
                alignItems: 'flex-end'
            }}
        >
            <CommentList
                list={props.list || []}
                commentConfig={props.commentConfig}
            />
            <CreateComment config={props.commentConfig} />
        </div>
    );
};

const CommentPanel = (props: ICommentPanelProps) => {
    const styles = useStyles();
    const [commentList, setCommentList] = React.useState<IComment[]>([]);
    const { layoutStore, commentStore } = useStore();
    const location = useLocation();
    const pathName = props.commentConfig?.path ?? location.pathname;
    const isNewPath = pathName.includes('new');

    React.useEffect(() => {
        if (isNewPath) {
            setCommentList([]);
            return;
        }
        const list = commentStore.getCommentsAndAlertsByPath(pathName);
        setCommentList(list || []);
    }, [commentStore.registry.size, pathName, commentStore.isLoading]);

    const size = getSize(layoutStore.contentDimensions.width);
    if (isNewPath) {
        return <>{props.children}</>;
    }
    return (
        <div className={mergeClasses(styles.root, styles.flexColumn)}>
            <div className={styles.root}>
                <div className={styles.content}>{props.children}</div>
                {props.commentConfig?.isFullPage ? (
                    <FullPanel
                        list={commentList}
                        commentConfig={props.commentConfig}
                    />
                ) : (
                    <ChatPanel
                        commentConfig={props.commentConfig}
                        list={commentList}
                        open={props.isOpen}
                        setOpen={props.setOpen}
                        size={size}
                    />
                )}
            </div>
        </div>
    );
};
export default observer(CommentPanel);
