import { http, HttpResponse } from 'msw';
import { BANKRUPTCY_COMMENTS } from '../constants/BANKRUPTCY_COMMENTS';
import { DomainEntityCommentReactModel } from '../../../TypeScript/DomainEntityCommentReactModel';
import { ReactResponseListModel } from '../../../TypeScript/CommentsReactController.List.response';

type Params = {
    id: string;
};
type Request = {};
export const getBankruptcyComments = http.get<
    Params,
    Request,
    ReactResponseListModel<DomainEntityCommentReactModel>
    >(`/CommentsReact/List/145701560`, async ({ params }) => {
        return HttpResponse.json(BANKRUPTCY_COMMENTS);
    }
);
