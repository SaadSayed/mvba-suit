/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { CommonServicePartyReactModel } from "./CommonServicePartyReactModel";
import { Alert } from "./Alert";

export interface ReactResponseModel<CommonServicePartyReactModel> {
    Item: CommonServicePartyReactModel | null;
    Alert: Alert;
    AsyncNotifications: Alert[];
}
