import { http, HttpResponse } from 'msw';
import { ReactResponseListModel } from '../../../TypeScript/ListsController.GetSubjurisdictionsForJurisdiction.response';
import { ListAPI } from '../../../app/api/lists/constants';
import { SUB_L027AD } from '../constants/SUB_L027AD';
import { SUB_L163 } from '../constants/SUB_L163';
import { SUB_L209AD } from '../constants/SUB_L209AD';
import { SUB_L230C2 } from '../constants/SUB_L230C2';
import { SUB_L233S1 } from '../constants/SUB_L233S1';
import { ReactSubjurisdictionListModel } from '../../../TypeScript/ReactSubjurisdictionListModel';
import { SUB_L001 } from '../constants/SUB_L001';

type Params = {
    id: string;
};
type Request = {};

export const getSubjurisdictionsForJurisdiction = http.get<
    Params,
    Request,
   ReactResponseListModel<ReactSubjurisdictionListModel>
>(`${ListAPI.getSubjurisdictionsForJurisdiction}/:id`, async ({ params }) => {
    switch (params.id) {
        case 'L001':
            return HttpResponse.json(SUB_L001);
        case 'L027AD':
            return HttpResponse.json(SUB_L027AD);
        case 'L163':
            return HttpResponse.json(SUB_L163);
        case 'L209AD':
            return HttpResponse.json(SUB_L209AD);
        case 'L230C2':
            return HttpResponse.json(SUB_L230C2);
        case 'L233S1':
            return HttpResponse.json(SUB_L233S1);
        default:
            return HttpResponse.json(SUB_L027AD);
    }
});
