export function getRowId<Type>(item: Type): string {
    if (typeof item === 'object' && item !== null && 'id' in item) {
        return (item as any).id;
    } else {
        console.error('Invalid item structure: missing "id" property.', item);
        return '';
    }
}
