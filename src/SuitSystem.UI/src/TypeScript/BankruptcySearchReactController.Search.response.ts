/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { BankruptcyCaseListingReactModel } from "./BankruptcyCaseListingReactModel";
import { Alert } from "./Alert";
import { Pagination } from "./Pagination";

export interface ReactPageableResponseListModel<BankruptcyCaseListingReactModel> {
    Items: BankruptcyCaseListingReactModel[];
    Alert: Alert;
    AsyncNotifications: Alert[];
    Pagination: Pagination | null;
}
