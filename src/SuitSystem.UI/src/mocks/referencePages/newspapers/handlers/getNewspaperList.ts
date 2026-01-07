import { http, HttpResponse } from 'msw';

import { NEWSPAPER_LIST } from '../constants/NEWSPAPER_LIST';
import { ReactResponseListModel } from '../../../../TypeScript/NewspapersController.List.response';
import { NewspaperModel } from '../../../../TypeScript/NewspaperModel';
import { NewspapersAPI } from '../../../../app/api/referencePages/newspapers/constants';

type Params = {};
type Request = {};
export const getNewspaperList = http.get<
    Params,
    Request,
    ReactResponseListModel<NewspaperModel>
>(
    NewspapersAPI.List,
   async () => {
        return HttpResponse.json(NEWSPAPER_LIST);
    }
);
