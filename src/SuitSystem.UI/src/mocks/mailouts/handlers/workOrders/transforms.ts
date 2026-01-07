import { WorkOrderModel } from '../../../../TypeScript/WorkOrderModel';
import { Request as UpdateRequest } from '../../../../TypeScript/WorkOrdersController.Update.request';
import { Request as CreateRequest } from '../../../../TypeScript/WorkOrdersController.Create.request';
import { SETUP } from '../../constants/workOrders/SETUP';

export function updateRequestToResponse(
    request: UpdateRequest,
    id = `Test-${Math.floor(Math.random() * 1000)}`
): WorkOrderModel {
    return {
        ...request,
        ...SETUP.Item,
        ...{
            Id: id,
            UpdateCompleteDate: new Date().toISOString(),
            JobCompleteDate: new Date().toISOString(),
            Comments: '',
            HasFiles: false,
            Events: [], 
            EventComments: [],
            CurrentTaxYear: new Date().toISOString(),
            LetterCode: "3307A",
        }
    };
}

// Create and Update Request don't have sufficient overlap. 
// This function is a copy of the previous function with a different name.
// TODO remove this function. 
export function createRequestToResponse(
    request: CreateRequest,
    id = `Test-${Math.floor(Math.random() * 1000)}`
): WorkOrderModel {
    return {
        ...request,
        ...SETUP.Item,
        ...{
            Id: id,
            UpdateCompleteDate: new Date().toISOString(),
            JobCompleteDate: new Date().toISOString(),
            Comments: '',
            HasFiles: false,
            Events: [], 
            EventComments: [],
            CurrentTaxYear: new Date().toISOString(),
            LetterCode: "3307A",
            DateMailed: new Date().toISOString(),
        }
    };
}
