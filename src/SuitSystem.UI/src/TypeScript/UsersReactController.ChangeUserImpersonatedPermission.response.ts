/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { PermissionReactModel } from "./PermissionReactModel";
import { Alert } from "./Alert";

export interface ReactResponseModel<PermissionReactModel> {
    Item: PermissionReactModel | null;
    Alert: Alert;
    AsyncNotifications: Alert[];
}
