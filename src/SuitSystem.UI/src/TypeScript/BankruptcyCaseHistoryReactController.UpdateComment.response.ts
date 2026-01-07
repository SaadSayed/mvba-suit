/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { BankruptcyHistoryEventReactModel } from "./BankruptcyHistoryEventReactModel";
import { Alert } from "./Alert";

export interface ReactResponseModel<BankruptcyHistoryEventReactModel> {
    Item: BankruptcyHistoryEventReactModel | null;
    Alert: Alert;
    AsyncNotifications: Alert[];
}
