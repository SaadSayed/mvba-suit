import { describe, it, expect } from 'vitest';
import { isValidString
 } from '../isValidString';

describe('isValidString', () => {
    it('should return true for a non-empty string', () => {
        expect(isValidString('hello')).toBe(true);
    });

    it('should return false for an empty string', () => {
        expect(isValidString('')).toBe(false);
    });

    it('should return false for a string with only spaces', () => {
        expect(isValidString('   ')).toBe(false);
    });

    it('should return false for undefined', () => {
        expect(isValidString(undefined)).toBe(false);
    });

    it('should return false for null', () => {
        expect(isValidString(null as any)).toBe(false);
    });

    it('should return true for a string with leading/trailing spaces and non-space characters', () => {
        expect(isValidString('  test  ')).toBe(true);
    });

    it('should return true for a string with special characters', () => {
        expect(isValidString('!@#$%^&*')).toBe(true);
    });
});