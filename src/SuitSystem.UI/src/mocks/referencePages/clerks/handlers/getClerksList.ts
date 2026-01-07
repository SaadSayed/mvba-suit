import { http, HttpResponse } from 'msw';
import { CLERKS_LIST } from '../constants/CLERKS_LIST';
import { ReactResponseListModel } from '../../../../TypeScript/ClerksController.List.response';
import { ClerkModel } from '../../../../TypeScript/ClerkModel';
import { ClerksAPI } from '../../../../app/api/referencePages/clerks/constants';

type Params = {} 
type Request = {}

export const getClerksList = http.get<
    Params,
    Request,
    ReactResponseListModel<ClerkModel>
>(
    ClerksAPI.List,
    () => {
        return HttpResponse.json(CLERKS_LIST);
    }
);
