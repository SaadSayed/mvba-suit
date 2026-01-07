import { describe, it, expect } from 'vitest';
import { getFilteredList } from '../ListSearch';

type Item = { id: string; name: string; code: string; notes?: string };

const items: Item[] = [
  { id: '1', name: 'Alpha Bravo', code: 'AB-123', notes: 'First item' },
  { id: '2', name: 'Charlie Delta', code: 'CD-456', notes: 'Second item' },
  { id: '3', name: 'Echo Foxtrot', code: 'EF-789' },
];

const getItemArray = (i: Item) => [i.name, i.code, i.notes ?? ''];

describe('getFilteredList', () => {
  it('returns all items when searchTerm is empty', () => {
    const result = getFilteredList(items, '', getItemArray);
    expect(result.length).toBe(3);
  });

  it('filters items by single keyword', () => {
    const result = getFilteredList(items, 'charlie', getItemArray);
    expect(result.map((x) => x.id)).toEqual(['2']);
  });

  it('filters items by multiple substrings (AND)', () => {
    const result = getFilteredList(items, 'alpha 123', getItemArray);
    expect(result.map((x) => x.id)).toEqual(['1']);
  });

  it('is case-insensitive and matches across mapped fields', () => {
    const result = getFilteredList(items, 'ef-789', getItemArray);
    expect(result.map((x) => x.id)).toEqual(['3']);
  });
});
