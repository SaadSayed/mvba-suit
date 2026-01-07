/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { ClerkModel } from "./ClerkModel";
import { Alert } from "./Alert";

export interface ReactResponseModel<ClerkModel> {
    Item: ClerkModel | null;
    Alert: Alert;
    AsyncNotifications: Alert[];
}
