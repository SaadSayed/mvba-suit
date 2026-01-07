import { describe, it, expect } from 'vitest';
import { parseDigits } from '../parseDigits';
describe('parseDigits', () => {
    it('should return all digits from a string', () => {
        expect(parseDigits('abc123def456')).toBe('123456');
    });

    it('should return an empty string if there are no digits', () => {
        expect(parseDigits('abcdef')).toBe('');
    });

    it('should handle strings with only digits', () => {
        expect(parseDigits('9876543210')).toBe('9876543210');
    });

    it('should handle empty string input', () => {
        expect(parseDigits('')).toBe('');
    });

    it('should handle strings with spaces and digits', () => {
        expect(parseDigits('a 1 b 2 c 3')).toBe('123');
    });

    it('should handle strings with special characters and digits', () => {
        expect(parseDigits('!@#12$%^34&*')).toBe('1234');
    });

    it('should handle strings with single digit', () => {
        expect(parseDigits('a1b')).toBe('1');
    });
});
