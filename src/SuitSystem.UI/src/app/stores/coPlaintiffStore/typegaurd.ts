import { ICoPlaintiff, ICoPlaintiffListItem } from "../../interfaces/ICoPlaintiff";

export function isCoPlaintiff(item: ICoPlaintiff | ICoPlaintiffListItem | undefined): boolean {
    if (!item) {
        return false;
    } else {
        return 'amountType' in item;
    }
}