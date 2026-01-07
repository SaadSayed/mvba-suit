import { describe, it, expect } from 'vitest';
import { stripDecimalForCurrency } from '../stripDecimalForCurrency';

describe('stripDecimalForCurrency', () => {
    it('should remove decimal if .00', () => {
        expect(stripDecimalForCurrency(100)).toBe('100');
        expect(stripDecimalForCurrency('100.00')).toBe('100');
    });

    it('should keep two decimal places if not .00', () => {
        expect(stripDecimalForCurrency(100.25)).toBe('100.25');
        expect(stripDecimalForCurrency('100.50')).toBe('100.50');
        expect(stripDecimalForCurrency(0.99)).toBe('0.99');
    });

    it('should handle numbers with more than two decimals', () => {
        expect(stripDecimalForCurrency(123.456)).toBe('123.46');
        expect(stripDecimalForCurrency('123.456')).toBe('123.46');
    });

    it('should return empty string for invalid input', () => {
        expect(stripDecimalForCurrency('abc')).toBe('');
        expect(stripDecimalForCurrency(NaN)).toBe('');
        expect(stripDecimalForCurrency('')).toBe('');
    });

    it('should handle negative numbers', () => {
        expect(stripDecimalForCurrency(-100)).toBe('-100');
        expect(stripDecimalForCurrency('-100.25')).toBe('-100.25');
        expect(stripDecimalForCurrency(-123.456)).toBe('-123.46');
    });

    it('should handle zero', () => {
        expect(stripDecimalForCurrency(0)).toBe('0');
        expect(stripDecimalForCurrency('0.00')).toBe('0');
        expect(stripDecimalForCurrency('0.50')).toBe('0.50');
    });
});
