import Debug from 'debug';
import { http, HttpResponse } from 'msw';
import { JurisdictionDefaultAPI } from '../../../../app/api/mailout/jurisdictionDefaults/constants';
import { JurisdictionDefaultModel } from '../../../../TypeScript/JurisdictionDefaultModel';
import { ReactResponseModel } from '../../../../TypeScript/JurisdictionDefaultsController.Get.response';
import { JURISDICTION_DEFAULT } from '../../constants/jurisdictionDefaults/JURISDICTION_DEFAULT';
const log = Debug('mocks:mailouts:getJurisdictionDefault');

type Params = {
    id: string;
}
type Request = {}

export const getJurisdictionDefault = http.get<
    Params,
    Request,
    ReactResponseModel<JurisdictionDefaultModel>
>(
    `${JurisdictionDefaultAPI.Get}:id`,
    async ({request, params }) => {
        const id =  params.id;
        log('id: ', id);
        return HttpResponse.json(JURISDICTION_DEFAULT);
    }
);
