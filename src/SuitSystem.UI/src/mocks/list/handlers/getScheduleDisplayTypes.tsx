import { http, HttpResponse } from 'msw';
import { ListModel } from '../../../TypeScript/ListsController.GetScheduleDisplayTypes.response';
import { SCHEDULE_DISPLAY_TYPES } from '../constants/SCHEDULE_DISPLAY_TYPES';
import { ListAPI } from '../../../app/api/lists/constants';

type Params = {};
type Request = {};

export const getScheduleDisplayTypes = http.get<Params, Request, ListModel>(
    ListAPI.GetScheduleDisplayTypes,
    async () => {
        return HttpResponse.json(SCHEDULE_DISPLAY_TYPES);
    }
);
