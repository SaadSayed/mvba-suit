import { createComment } from "./createComment";
import { deleteComment } from "./deleteComment";
import { getComment } from "./getComment";
import { getCommentList } from "./getCommentList";
import { updateComment } from "./updateComment";

export default {
    list: getCommentList,
    get: getComment,
    create: createComment,
    update: updateComment,
    delete: deleteComment
}