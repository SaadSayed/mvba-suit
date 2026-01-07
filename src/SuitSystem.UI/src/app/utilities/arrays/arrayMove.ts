

export function arrayMove<T>(arr: T[], fromIndex: number, toIndex: number) {
    if (arr.length <= 0) return arr;
    const lastIndex = arr.length -1;
    if (fromIndex <= lastIndex && toIndex <= lastIndex ) {
        var element = arr[fromIndex];
        arr.splice(fromIndex, 1);
        arr.splice(toIndex, 0, element);
        return arr;
    } else {
        console.error(`The function 'arrayMove' index(s) fromIndex: ${fromIndex} and toIndex: ${toIndex} were outside of the array bounds for array: ${arr}`);
        return arr;
    }
}