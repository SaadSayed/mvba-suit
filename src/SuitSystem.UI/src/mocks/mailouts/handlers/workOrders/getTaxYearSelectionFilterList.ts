import { http, HttpResponse } from 'msw';
import { WorkOrderAPI } from '../../../../app/api/mailout/workOrders/constants';
import { ListModel } from '../../../../TypeScript/ListsController.GetTaxYearFilterTypes.response';
import { TAX_YEAR_FILTER_LIST } from '../../constants/workOrders/TAX_YEAR_FILTER_LIST';

type Params = {};
type Request = {};
export const getTaxYearSeleectionFilterList = http.get<
    Params,
    Request,
    ListModel
>(WorkOrderAPI.GetTaxYearFilterTypes,
     async ({ params }) => {
    return HttpResponse.json(TAX_YEAR_FILTER_LIST);
});
