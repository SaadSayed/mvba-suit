import { observer } from 'mobx-react-lite';
import { useStore } from '../../../app/stores/store';
import { ICommentConfig } from '../SideNav/PageWithPanelScroll';
import CommentTextarea from './ComentTextarea';

interface ICreateCommentProps {
    // The config can be used to determine how the comment should be created
    config: ICommentConfig; // <-- future proofing
}


const CreateComment = (props: ICreateCommentProps) => {
    const { commentStore } = useStore();

    return (
        <>
          <CommentTextarea
            config={props.config}
            onSave={commentStore.createComment}
            saveText="Create"
          />
        </>
    );
};
export default observer(CreateComment);
