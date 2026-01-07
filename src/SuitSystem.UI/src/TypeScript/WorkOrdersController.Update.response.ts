/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { WorkOrderModel } from "./WorkOrderModel";
import { Alert } from "./Alert";

export interface ReactResponseModel<WorkOrderModel> {
    Item: WorkOrderModel | null;
    Alert: Alert;
    AsyncNotifications: Alert[];
}
