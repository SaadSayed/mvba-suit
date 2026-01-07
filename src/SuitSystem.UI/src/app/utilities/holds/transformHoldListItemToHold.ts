import { HoldListItem } from "../../../TypeScript/HoldListItem";
import { IHoldListItem } from "../../interfaces/IHold";

export function transformHoldListItemToHold(holdListItem: HoldListItem): IHoldListItem {
    return {
        id: holdListItem.Id,
        name: holdListItem.Name,
        priority: holdListItem.Priority
    };
}