import { describe, it, expect } from 'vitest';
import { createFullStringSearch, getFilteredList } from '../ListSearch';

describe('ListSearch utilities', () => {
  it('createFullStringSearch should join and lowercase', () => {
    expect(createFullStringSearch(['Hello', 'World', '123'])).toBe('helloworld123');
  });

  it('getFilteredList should filter by single token', () => {
    const items = [
      { id: '1', name: 'Alpha Beta' },
      { id: '2', name: 'Gamma Delta' },
      { id: '3', name: 'Alpha Gamma' },
    ];
    const result = getFilteredList(items, 'alpha');
    expect(result.map(i => i.id)).toEqual(['1', '3']);
  });

  it('getFilteredList should filter by multiple tokens (AND)', () => {
    const items = [
      { id: '1', name: 'Alpha Beta' },
      { id: '2', name: 'Gamma Delta' },
      { id: '3', name: 'Alpha Gamma' },
    ];
    const result = getFilteredList(items, 'alpha gamma');
    expect(result.map(i => i.id)).toEqual(['3']);
  });

  it('getFilteredList should return items when searchTerm empty', () => {
    const items = [
      { id: '1', name: 'Alpha Beta' },
      { id: '2', name: 'Gamma Delta' },
      { id: '3', name: 'Alpha Gamma' },
    ];
    const result = getFilteredList(items, '');
    expect(result.length).toBe(3);
  });

  it('getFilteredList should honor custom mapper', () => {
    const items = [
      { id: '1', first: 'John', last: 'Doe' },
      { id: '2', first: 'Jane', last: 'Smith' },
    ];
    const mapper = (i: (typeof items)[number]) => [i.first, i.last];
    const result = getFilteredList(items, 'jane', mapper);
    expect(result.map(i => i.id)).toEqual(['2']);
    const noMatch = getFilteredList(items, 'jane doe', mapper); // AND-match across same item
    expect(noMatch.length).toBe(0);
  });
});
