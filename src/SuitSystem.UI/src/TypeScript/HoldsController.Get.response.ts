/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { HoldModel } from "./HoldModel";
import { Alert } from "./Alert";

export interface ReactResponseModel<HoldModel> {
    Item: HoldModel | null;
    Alert: Alert;
    AsyncNotifications: Alert[];
}
