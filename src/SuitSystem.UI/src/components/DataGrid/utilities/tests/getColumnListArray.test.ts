import { describe, it, expect } from 'vitest';
import { createTableColumn, TableColumnDefinition } from '@fluentui/react-components';
import { getColumnListArray } from '../getColumnListArray';

type Item = { id: string; name: string; count: number };

describe('getColumnListArray', () => {
  it('returns header-friendly column ids in order', () => {
    const columns: TableColumnDefinition<Item>[] = [
      createTableColumn<Item>({ columnId: 'name', renderHeaderCell: () => 'Name', renderCell: (i) => i.name }),
      createTableColumn<Item>({ columnId: 'count', renderHeaderCell: () => 'Count', renderCell: (i) => i.count.toString() }),
    ];
    expect(getColumnListArray(columns)).toEqual(['Name', 'Count']);
  });
});
