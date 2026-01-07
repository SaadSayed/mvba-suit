import { http, HttpResponse } from 'msw';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyCaseReactController.Get.response';
import { BankruptcyCaseReactModel } from '../../../../TypeScript/BankruptcyCaseReactModel';
import { CASE } from '../constants/CASE';
import { BankruptcyCaseAPI } from '../../../../app/api/bankruptcy/case/constants';

type Params = {
    id: string;
};
type Request = {};
export const getCase = http.get<
    Params,
    Request,
    ReactResponseModel<BankruptcyCaseReactModel>
    >(`${BankruptcyCaseAPI.Get}:id`, async ({ params }) => {
        return HttpResponse.json(CASE);
    }
);
