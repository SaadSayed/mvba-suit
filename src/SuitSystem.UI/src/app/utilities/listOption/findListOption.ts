import { KeyValue } from '../../../TypeScript/KeyValue';
import { IListOption } from '../../interfaces/IListOption';

export function findListOption(
    what?: string,
    array?: IListOption[]
): IListOption | undefined {
    if (what && array) {
        const found = array.find((item: IListOption) => {
            return (
                item?.label?.toLowerCase() === what?.toLowerCase() ||
                item?.value?.toLowerCase() === what?.toLowerCase()
            );
        });
        return found;
    } else {
        return undefined;
    }
}

export function findListOptions(
    what: string[],
    array: IListOption[]
): IListOption[] {
    let list = [];
    if (what && what.length > 0 && array && array.length > 0) {
        for (let i = 0; i < what.length; i++) {
            const found = array.find((item: IListOption) => {
                if (!item || !what[i] || typeof item.value !== 'string' || typeof what[i] !== 'string') {
                    return false;
                }
                return (
                    item?.label?.toLowerCase() === what[i]?.toLowerCase() ||
                    item?.value?.toLowerCase() === what[i]?.toLowerCase()
                );
            });
            if (found) {
                list.push(found);
            }
        }
        return list;
    } else {
        return [];
    }
}

export function findLabelGivenValue(
    what?: string,
    array?: IListOption[]
): string {
    if (what && array) {
        const found = array.find((item: IListOption) => {
            return item?.value?.toLowerCase() === what?.toLowerCase();
        });
        return found?.label ?? '';
    } else {
        return '';
    }
}

export function findLabelListGivenValueList(
    what: string[],
    array?: IListOption[]
): string[] {
    return what.map((value: string) => {
        return findLabelGivenValue(value, array);
    });
}

export function createStringLabelistFromValueList(
    what: string[],
    array?: IListOption[]
): string {
    const labelList = findLabelListGivenValueList(what, array);
    return labelList.join(', ');
}

export function findUnmatchedIds(
    what?: string[],
    array?: IListOption[]
): string[] {
    if ((what && what?.length > 0) && (array && array?.length > 0)) {
        const unmatchedIds: string[] = [];
        what.forEach((id: string) => {
            const found = array.find((item: IListOption) => {
                if (!item || !id || typeof item.value !== 'string' || typeof id !== 'string') {
                    return false;
                }
                return item?.value?.toLowerCase() === id?.toLowerCase();
            });
            if (!found) {
                unmatchedIds.push(id);
            }
        });
        return unmatchedIds;
    } else {
        return [];
    }
}
