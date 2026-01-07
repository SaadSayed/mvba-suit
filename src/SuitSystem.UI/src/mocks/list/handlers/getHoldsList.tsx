import { http, HttpResponse } from 'msw';
import { HOLDS_LIST } from '../constants/HOLDS_LIST';
import { ListModel } from '../../../TypeScript/ListsController.GetHolds.response';
import { ListAPI } from '../../../app/api/lists/constants';

type Params = {};
type Request = {};

export const getHoldsList = http.get<Params, Request, ListModel>(
    ListAPI.GetHolds,
    async () => {
        return HttpResponse.json(HOLDS_LIST);
    }
);
