import Debug from 'debug';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { WorkOrderAPI } from './constants';
import { Request } from "../../../../TypeScript/MassMailController.Generate.request";
import { Alert } from "../../../../TypeScript/MassMailController.Generate.response";
import { IGenerateMassmailFormData } from '../../../../pages/Mailouts/WorkOrders/GenerateMassmail/interfaces';

const log = Debug('api:mailouts:generateMassmail');

export const generateMassmail = async (
    workOrderId: string,
    data: IGenerateMassmailFormData,
): Promise<Alert> => {
    log("id: ", workOrderId);
    const request: Request = {
        WorkOrderNumber: workOrderId,
        Dataload: data.Dataload,
        BatchId: data.BatchId ?? null,
        RunType: data.RunType,
        TaxType: data.TaxType,
        TaxMin: data.TaxMin ?? null,
        TaxMax: data.TaxMax ?? null,
        AggregateTaxDueByOwner: data.AggregateTaxDueByOwner ?? false,
        ReportComments:'',
        FileFormat: data.FileFormat,
    }
    log("request: ", request);
    try {
        const response = await postAPI(WorkOrderAPI.GenerateMassmail, request);
        const dataResponse: Alert = response.data
        return dataResponse;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};