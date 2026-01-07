/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { WorkOrderFilterRequestModel } from "./WorkOrderFilterRequestModel";

export interface Request {
    ItemsPerPage: number;
    SearchTerm: string | null;
    PageNumber: number;
    SortBy: string | null;
    OrderByDescending: boolean;
    Filter: WorkOrderFilterRequestModel | null;
}
