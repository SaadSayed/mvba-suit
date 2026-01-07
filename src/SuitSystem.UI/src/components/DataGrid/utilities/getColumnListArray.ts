import { TableColumnDefinition } from '@fluentui/react-components';

export function getColumnListArray<T>(colums: TableColumnDefinition<T>[]) {
    return colums.map((column) => {
        const id = column.columnId.toString();
        const capitalized = id.charAt(0).toUpperCase() + id.slice(1);
        return capitalized;
    });
}

