/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { NewspaperModel } from "./NewspaperModel";
import { Alert } from "./Alert";

export interface ReactResponseModel<NewspaperModel> {
    Item: NewspaperModel | null;
    Alert: Alert;
    AsyncNotifications: Alert[];
}
