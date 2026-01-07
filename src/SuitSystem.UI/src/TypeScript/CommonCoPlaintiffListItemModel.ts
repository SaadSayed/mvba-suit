/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { ReactUsAddressModel } from "./ReactUsAddressModel";
import { ListItem } from "./ListItem";

export interface CommonCoPlaintiffListItemModel {
    Id: string;
    Address: ReactUsAddressModel;
    Name: string;
    ContactPersonName: string;
    CoPlaintiffType: ListItem;
    CountyIds: string[];
}
