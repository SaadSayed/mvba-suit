/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { CommonClaimsAgentReactModel } from "./CommonClaimsAgentReactModel";
import { Alert } from "./Alert";

export interface ReactResponseModel<CommonClaimsAgentReactModel> {
    Item: CommonClaimsAgentReactModel | null;
    Alert: Alert;
    AsyncNotifications: Alert[];
}
