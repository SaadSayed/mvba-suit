import { http, HttpResponse } from 'msw';
import { ListModel } from '../../../TypeScript/ListsController.GetPropertyTypes.response';
import { PROPERTY_TYPE_LIST } from '../constants/PROPERTY_TYPE_LIST';
import { ListAPI } from '../../../app/api/lists/constants';

type Params = {};
type Request = {};

export const getPropertyTypeList = http.get<Params, Request, ListModel>(
    ListAPI.GetPropertyTypes,
    async () => {
        return HttpResponse.json(PROPERTY_TYPE_LIST);
    }
);
