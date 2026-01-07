import { IListOption } from "../../interfaces/IListOption";

export function matchStringToListOption(what?: string, array?: IListOption[]): IListOption | undefined {
    if (what && array) {
        const found = array.find((item: IListOption) => {
            const regex = new RegExp("\\b" + item.label.toLowerCase() + "\\b");
            const regexV = new RegExp("\\b" + item.value.toLowerCase() + "\\b");
            const isMatch = regex.test(what.toLowerCase()) 
            const isMatchV = regexV.test(what.toLowerCase())
            if (isMatch) return item;
            if (isMatchV) return item;
        })
        return found;
    }
    else {
        return undefined;
    }
}

export function matchStringArrToListOptionArr(what?: string[], array?: IListOption[]): IListOption[] {
    const arr: IListOption[] = [];
    if (what && array) {
        for (let i = 0; i <= what.length; i++) {
            const match = matchStringToListOption(what[i], array);
            if (match) {
                arr.push(match)
            } else if (match !== undefined) {
                console.warn("match not found for ", what[i]);
            }
        }
    return arr;
    }
    else {
        return [];
    }
}