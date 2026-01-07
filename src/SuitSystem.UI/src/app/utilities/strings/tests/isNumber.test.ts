import { describe, it, expect } from 'vitest';
import { isNumber } from '../isNumber';

describe('isNumber', () => {
    it('should return true for valid numbers', () => {
        expect(isNumber('123')).toBe(true);
        expect(isNumber('0')).toBe(true);
        expect(isNumber('-123')).toBe(true);
        expect(isNumber('3.14')).toBe(true);
    });

    it('should return false for invalid numbers', () => {
        expect(isNumber('abc')).toBe(false);
        expect(isNumber('123abc')).toBe(false);
        expect(isNumber('')).toBe(false);
        expect(isNumber(' ')).toBe(false);
    });
});
