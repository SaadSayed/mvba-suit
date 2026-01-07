/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { SelectableListItem } from "./SelectableListItem";

export interface BatchListItemModel extends SelectableListItem {
    Name: string;
    IsDefault: boolean;
    DateCreated: Date | null;
    CreatedBy: string;
    Owner: string;
    CreatedByLoginName: string;
    OwnerLoginName: string;
}
