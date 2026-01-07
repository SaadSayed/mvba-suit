/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { LegalDocumentReactModel } from "./LegalDocumentReactModel";
import { Alert } from "./Alert";

export interface ReactResponseModel<LegalDocumentReactModel> {
    Item: LegalDocumentReactModel | null;
    Alert: Alert;
    AsyncNotifications: Alert[];
}
