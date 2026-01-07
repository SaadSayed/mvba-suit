import { http, HttpResponse } from 'msw';
import {  ReactResponseModel} from '../../../../TypeScript/BankruptcyCaseReactController.ShowTaxes.response';
import { SHOW_TAXES } from '../constants/SHOW_TAXES';
import { BankruptcyCaseAPI } from '../../../../app/api/bankruptcy/case/constants';
import { CaseTaxDisplayReactModel } from '../../../../TypeScript/CaseTaxDisplayReactModel';

type Params = {
    id: string;
};
type Request = {};
export const showTaxes = http.get<
    Params,
    Request,
    ReactResponseModel<CaseTaxDisplayReactModel>
    >(`${BankruptcyCaseAPI.ShowTaxes}:id`, async ({ params }) => {
        return HttpResponse.json(SHOW_TAXES);
    }
);
