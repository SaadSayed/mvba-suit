import { WorkOrderEventTotalModel } from '../../../../../TypeScript/WorkOrderEventTotalModel';
import { IWorkOrderEventTotal } from '../../../../../pages/Mailouts/WorkOrders/RunHistory/interface';
import { validateAndAlert } from './validateAndAlert';

export function APIToEventTotal(
    total: WorkOrderEventTotalModel
): IWorkOrderEventTotal {
    //validateAndAlert(total ?? {}, "Work Order Event Total");
    
    return {
        id: total.SubjurisdictionKey,
        subjurisdictionKey: total.SubjurisdictionKey,
        envelopeCount: total.EnvelopeCount,
        letterCount: total.LetterCount,
        propertyCount: total.PropertyCount,
        totalBaseTax: total.TotalBaseTax,
        totalCalculatedTax: total.TotalCalculatedTax,
        enterprisePropertyAccountIds: total.EnterprisePropertyAccountIds
    };
}
