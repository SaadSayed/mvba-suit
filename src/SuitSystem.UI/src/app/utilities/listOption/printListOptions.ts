import { IListOption } from '../../interfaces/IListOption';

export function printListOptions(list: IListOption[]): string {
    if (list.length === 0) {
        return ""
    }
    const stringArray = list.map((obj) => obj.label);
    // Concatenate the array elements with a comma separator
    let result = stringArray.join(', ');

    // Replace the last comma with the word 'and'
    const lastIndex = result.lastIndexOf(', ');
    if (lastIndex !== -1) {
        result =
            result.substring(0, lastIndex) +
            ' and' +
            result.substring(lastIndex + 1);
    }

    return result;
}
