import { IComment } from "../../../app/api/comments/interfaces";
import { ICommentConfig } from "../SideNav/PageWithPanelScroll";
import ChatBubble from "./ChatBubble";

interface IOwnProps {
    list: IComment[];
    commentConfig: ICommentConfig;
}
const CommentList = (props: IOwnProps) => {
    return (<>
        {props.list.map((comment) => (
            <ChatBubble
                key={comment.id}
                commentConfig={props.commentConfig}
                comment={comment} 
            />))
        }
    </>)
}
export default CommentList;