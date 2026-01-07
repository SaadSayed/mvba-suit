import { http, HttpResponse } from 'msw';
import { ReactResponseListModel } from '../../../TypeScript/ListsController.GetDataloadsForJurisdiction.response';
import { DATALOADS } from '../constants/DATALOADS';
import { ListAPI } from '../../../app/api/lists/constants';
import { ListItem } from '../../../TypeScript/ListItem';

type Params = {
    id: string;
};
type Request = {};

export const getDataloadsForJurisdiction = http.get<
    Params,
    Request,
    ReactResponseListModel<ListItem>
>(`${ListAPI.GetDataloadsForJurisdiction}/:id`, async () => {
    return HttpResponse.json(DATALOADS);
});
