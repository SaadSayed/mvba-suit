import { isValidDate } from '../isValidDate';
import { describe, it, expect } from 'vitest';

describe('isValidDate', () => {
    it('returns true for a valid date', () => {
        expect(isValidDate(2024, 6, 10)).toBe(true); // June 10, 2024
    });

    it('returns false for an invalid day', () => {
        expect(isValidDate(2024, 2, 30)).toBe(false); // Feb 30, 2024
    });

    it('returns true for leap year Feb 29', () => {
        expect(isValidDate(2024, 2, 29)).toBe(true); // Feb 29, 2024
    });

    it('returns false for non-leap year Feb 29', () => {
        expect(isValidDate(2023, 2, 29)).toBe(false); // Feb 29, 2023
    });

    it('returns false for month < 1', () => {
        expect(isValidDate(2024, 0, 10)).toBe(false);
    });

    it('returns false for month > 12', () => {
        expect(isValidDate(2024, 13, 10)).toBe(false);
    });

    it('returns false for day < 1', () => {
        expect(isValidDate(2024, 5, 0)).toBe(false);
    });

    it('returns false for day > days in month', () => {
        expect(isValidDate(2024, 4, 31)).toBe(false); // April has 30 days
    });

    it('returns true for December 31', () => {
        expect(isValidDate(2024, 12, 31)).toBe(true);
    });

    it('returns true for January 1', () => {
        expect(isValidDate(2024, 1, 1)).toBe(true);
    });
});
