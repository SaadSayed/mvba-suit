import { http, HttpResponse } from 'msw';
import { ReactResponseModel } from '../../../TypeScript/HoldsController.Get.response';
import { HOLD } from '../constants/HOLD';
import { HoldModel } from '../../../TypeScript/HoldModel';

type Params = {
    id: string;
};
type Request = {};

export const getHold = http.get<
    Params,
    Request,
    ReactResponseModel<HoldModel> 
>(
    '/Holds/Get/:id',
    (request) => {
        const id =  request.params.id;
        return HttpResponse.json(HOLD);
    }
);
