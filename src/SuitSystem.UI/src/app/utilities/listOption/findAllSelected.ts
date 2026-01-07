export function findAllSelected<T extends { isSelected: boolean }>(list: T[]): T[] {
    const selectedArr = []
    for (let i = 0; i < list.length; i++) {
        if (list[i].isSelected) {
            selectedArr.push(list[i]);
        }
    }
    return selectedArr;
}