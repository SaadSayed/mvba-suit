/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { UserReactModel } from "./UserReactModel";
import { Alert } from "./Alert";

export interface ReactResponseModel<UserReactModel> {
    Item: UserReactModel | null;
    Alert: Alert;
    AsyncNotifications: Alert[];
}
