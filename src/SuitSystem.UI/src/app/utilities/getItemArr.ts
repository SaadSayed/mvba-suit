
export function getItemArr<T extends {}>(item: T): string[] {
    return Object.values(item);
}