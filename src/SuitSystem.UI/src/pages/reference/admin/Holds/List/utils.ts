import { IHoldListItem } from "../../../../../app/interfaces/IHold";

export function getHoldsItemArr(hold: IHoldListItem): string[] {
    return [
        hold.name,
    ]
}