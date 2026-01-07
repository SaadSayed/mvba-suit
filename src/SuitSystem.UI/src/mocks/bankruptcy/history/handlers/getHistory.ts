import { http, HttpResponse } from 'msw';
import { BankruptcyHistoryAPI } from '../../../../app/api/bankruptcy/caseHistory/constants';
import { HISTORY_LIST } from '../constants/HISTORY_LIST';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyCaseHistoryReactController.List.response';
import { BankruptcyHistoryEventReactModel } from '../../../../TypeScript/BankruptcyHistoryEventReactModel';
type Params = {
    id: string;
};
type Request = {};

export const getHistory = http.get<
    Params,
    Request,
    ReactResponseListModel<BankruptcyHistoryEventReactModel>
>(`${BankruptcyHistoryAPI.GetEventHistory}:id`, async ({ params }) => {
    return HttpResponse.json(HISTORY_LIST);
});
