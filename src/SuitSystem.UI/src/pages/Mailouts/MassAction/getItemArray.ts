import { IJurisdictionLetterListItem } from "../JurisdictionDefaults/LetterSettings/interfaces";

export function getItemArray(item: IJurisdictionLetterListItem): string[] {
    return [
        item.jurisdictionDefaultName,
        item.letterTemplateName
    ];
}