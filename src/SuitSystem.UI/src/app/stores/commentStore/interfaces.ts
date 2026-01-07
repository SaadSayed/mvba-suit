import { CommentType } from "../../api/comments/interfaces";


export interface ICreateRequest {
    domainId: string;
    path: string;
    text: string;
    type: CommentType;
}

export interface IUpdateRequest {
    id: string;
    text: string;
    type: CommentType;
}