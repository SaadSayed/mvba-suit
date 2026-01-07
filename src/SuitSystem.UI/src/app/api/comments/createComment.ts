import Debug from 'debug';
import { ReactResponseModel } from '../../../TypeScript/CommentsReactController.Create.response';
import { Request } from '../../../TypeScript/CommentsReactController.Create.request';

import { getAPI, postAPI } from '../configuration/axiosMethodCalls';
import { CommentAPI } from './constants';
import { APIToComment } from './transforms';
import { DomainEntityCommentReactModel } from '../../../TypeScript/DomainEntityCommentReactModel';
import { IComment } from './interfaces';
const log = Debug('app:coments:getCommentList');

export const createComment = async (request: Request): Promise<IComment> => {
  
    try {
        const response = await postAPI(CommentAPI.Create, request);
        const dataResponse: ReactResponseModel<DomainEntityCommentReactModel> = response.data 
   
        return APIToComment(
            dataResponse.Item
        );
 
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
