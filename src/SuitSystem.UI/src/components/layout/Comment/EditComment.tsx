import { observer } from 'mobx-react-lite';
import { useStore } from '../../../app/stores/store';
import { ICommentConfig } from '../SideNav/PageWithPanelScroll';
import {
    Button,
    Divider,
    Input,
    makeStyles,
    Textarea,
    tokens,
    Toolbar,
    ToolbarButton,
    ToolbarProps,
    ToolbarToggleButton,
    Tooltip
} from '@fluentui/react-components';
import { SearchIcon, SendIcon } from '../../icons';
import { use } from 'chai';
import { useState } from 'react';
import { AlertIcon } from '../../icons/AlertIcon';
import { set } from 'date-fns';
import { IUpdateRequest } from '../../../app/stores/commentStore/interfaces';
import { APIToCommentType } from '../../../app/api/comments/transforms';
import { useLocation, useParams } from "react-router-dom";
import { IComment } from '../../../app/api/comments/interfaces';
import { CloseIcon } from '../../icons/CloseIcon';
import Spinner from '../../Spinner';
import CommentTextarea from './ComentTextarea'; 

interface IOwnProps {
    config: ICommentConfig; // <-- future proofing
    comment: IComment;
    editToggle: () => void;
}

const EditComment = (props: IOwnProps) => {
    const { commentStore } = useStore();

    return (
        <>
            <CommentTextarea
                config={props.config}
                onSave={commentStore.updateComment}
                saveText="Update"
                comment={props.comment}
                editToggle={props.editToggle}
            />
        </>
    );
};
export default observer(EditComment);
