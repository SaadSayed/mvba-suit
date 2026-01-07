/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { EntityReactModel } from "./EntityReactModel";
import { Alert } from "./Alert";

export interface ReactResponseModel<EntityReactModel> {
    Item: EntityReactModel | null;
    Alert: Alert;
    AsyncNotifications: Alert[];
}
