import { http, HttpResponse } from 'msw';
import { ATTORNEY_LIST } from '../constants/ATTORNEY_LIST';
import { ReactResponseListModel } from '../../../TypeScript/AttorneysReactController.List.response';
import { AttorneyReactModel } from '../../../TypeScript/AttorneyReactModel';
type Params = {};
type Request = {};

export const getAttorneyList = http.get<
    Params,
    Request,
    ReactResponseListModel<AttorneyReactModel>
>('/AttorneysReact/List', async () => {
    return HttpResponse.json(ATTORNEY_LIST);
});
