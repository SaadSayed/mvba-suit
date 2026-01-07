import Debug from 'debug';
import { ReactResponseModel } from '../../../TypeScript/CommentsReactController.Update.response';
import { Request } from '../../../TypeScript/CommentsReactController.Update.request';

import { getAPI, postAPI, putAPI } from '../configuration/axiosMethodCalls';
import { CommentAPI } from './constants';
import { APIToComment } from './transforms';
import { DomainEntityCommentReactModel } from '../../../TypeScript/DomainEntityCommentReactModel';
import { IComment } from './interfaces';
const log = Debug('app:coments:getCommentList');

export const updateComment = async (request: Request): Promise<IComment> => {
  
    try {
        const response = await putAPI(CommentAPI.Update, request);
        const dataResponse: ReactResponseModel<DomainEntityCommentReactModel> = response.data 
   
        return APIToComment(
            dataResponse.Item
        );
 
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
