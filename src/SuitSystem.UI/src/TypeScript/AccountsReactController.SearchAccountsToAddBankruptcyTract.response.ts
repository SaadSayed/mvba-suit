/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { PropertyAccountSearchResultReactModel } from "./PropertyAccountSearchResultReactModel";
import { Alert } from "./Alert";
import { Pagination } from "./Pagination";

export interface ReactPageableResponseListModel<PropertyAccountSearchResultReactModel> {
    Items: PropertyAccountSearchResultReactModel[];
    Alert: Alert;
    AsyncNotifications: Alert[];
    Pagination: Pagination | null;
}
