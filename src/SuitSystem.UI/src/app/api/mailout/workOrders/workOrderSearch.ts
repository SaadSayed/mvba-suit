import Debug from 'debug';
import { Request } from "../../../../TypeScript/WorkOrdersController.Search.request";
import { ReactPageableResponseListModel } from "../../../../TypeScript/WorkOrdersController.Search.response";

import { loadPostAPICall } from '../../configuration/axiosMethodCalls';
import { transformAPIToWorkOrderListItem } from '../../../../pages/Mailouts/WorkOrders/List/utils';
import { WorkOrderAPI } from './constants';
import { WorkOrderListItemModel } from '../../../../TypeScript/WorkOrderListItemModel';
import { IWorkOrderListItem } from '../../../../pages/Mailouts/WorkOrders/List/interfaces';
import { PaginatedResult, PagingParams } from '../../../stores/pagination';
import { checkResponseListModel } from '../../utils';
const log = Debug('api:mailouts:workOrderSearch');

export const workOrderSearch = async (
    request: Request
): Promise<PaginatedResult<IWorkOrderListItem[]>> => {
    try {
        const response = await loadPostAPICall(WorkOrderAPI.Search, request);
        const dataResponse: ReactPageableResponseListModel<WorkOrderListItemModel> = response.data 
        checkResponseListModel(dataResponse);
        const workOrders = dataResponse.Items;
        const list =  workOrders.map(transformAPIToWorkOrderListItem);
        const pagination =  new PagingParams(dataResponse?.Pagination ?? undefined);
        return new PaginatedResult<IWorkOrderListItem[]>(list, pagination);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};