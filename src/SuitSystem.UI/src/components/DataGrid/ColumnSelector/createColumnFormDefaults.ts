export function createColumnFormDefaults(
    ids: string[],
    currentIds: string[] = []
): Record<string, boolean> {
    return ids.reduce<Record<string, boolean>>((acc, id) => {
        acc[id] = currentIds.includes(id);
        return acc;
    }, {});
}
