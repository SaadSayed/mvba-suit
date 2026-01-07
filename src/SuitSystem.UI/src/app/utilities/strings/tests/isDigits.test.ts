import { describe, it, expect } from 'vitest';
import { isDigits } from '../isDigits';

describe('isDigits', () => {
    it('returns true for a single digit', () => {
        expect(isDigits('5')).toBe(true);
    });

    it('returns true for multiple digits', () => {
        expect(isDigits('1234567890')).toBe(true);
    });

    it('returns false for an empty string', () => {
        expect(isDigits('')).toBe(false);
    });

    it('returns false for a string with letters', () => {
        expect(isDigits('123abc')).toBe(false);
    });

    it('returns false for a string with spaces', () => {
        expect(isDigits('123 456')).toBe(false);
    });

    it('returns false for a string with special characters', () => {
        expect(isDigits('123-456')).toBe(false);
    });

    it('returns false for a string with a decimal point', () => {
        expect(isDigits('123.456')).toBe(false);
    });

    it('returns false for a string with a negative sign', () => {
        expect(isDigits('-123')).toBe(false);
    });

    it('returns true for a long string of digits', () => {
        expect(isDigits('98765432101234567890')).toBe(true);
    });
});
