
export function findIsSelected<T extends { isSelected: boolean }>(list: T[]): T | undefined{
    return list.find(item => item.isSelected);
}