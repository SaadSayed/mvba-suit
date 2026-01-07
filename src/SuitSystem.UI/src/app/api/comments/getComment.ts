import Debug from 'debug';
import { ReactResponseModel } from '../../../TypeScript/CommentsReactController.Get.response';

import { getAPI } from '../configuration/axiosMethodCalls';
import { CommentAPI } from './constants';
import { APIToComment } from './transforms';
import { DomainEntityCommentReactModel } from '../../../TypeScript/DomainEntityCommentReactModel';
import { IComment } from './interfaces';
const log = Debug('app:coments:getCommentList');

export const getComment = async (id: string): Promise<IComment> => {
    try {
        const response = await getAPI(`${CommentAPI.Get}/${id}`);
        const dataResponse: ReactResponseModel<DomainEntityCommentReactModel> = response.data 
   
        return APIToComment(
            dataResponse.Item
        );
 
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
