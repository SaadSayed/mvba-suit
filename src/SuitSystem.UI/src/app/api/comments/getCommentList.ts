import Debug from 'debug';
import { ReactResponseListModel } from '../../../TypeScript/CommentsReactController.List.response';

import { getAPI } from '../configuration/axiosMethodCalls';
import { CommentAPI } from './constants';
import { DomainEntityCommentReactModel } from '../../../TypeScript/DomainEntityCommentReactModel';
import { APIToComment } from './transforms';
import { IComment } from './interfaces';
const log = Debug('app:coments:getCommentList');

export const getCommentList = async (domainId: string): Promise<IComment[]> => {
    try {
        const response = await getAPI(`${CommentAPI.List}/${domainId}`);
        const dataResponse: ReactResponseListModel<DomainEntityCommentReactModel>  = response.data

        return dataResponse.Items.map(APIToComment)
 
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
