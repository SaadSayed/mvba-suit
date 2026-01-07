import { ILetterTemplateListItem } from './interfaces';

export function getItemArr(item: ILetterTemplateListItem): string[] {
    return [
        item.name,
        item.id.toString(),
        item.displayOrderNumber.toString(),
        item.status,
    ]
}