import { camelCaseToWords } from "../camelCaseToWords";
import {  describe, it, expect } from 'vitest';

describe('camelCaseToWords', () => {
  it('should convert camel case to words', () => {
    expect(camelCaseToWords('camelCase')).toBe('Camel Case');
  });

  it('should convert camel case to words with multiple words', () => {
    expect(camelCaseToWords('camelCaseToWords')).toBe('Camel Case To Words');
  });

  it('should also work with Pascal Case', () => {
    expect(camelCaseToWords('PascalCase')).toBe('Pascal Case');
  });
})