import { describe, it, expect } from 'vitest';
import { isLetters } from '../isLetters';
describe('isLetters', () => {
    it('should return true for only letters', () => {
        expect(isLetters('HelloWorld')).toBe(true);
        expect(isLetters('abcXYZ')).toBe(true);
    });

    it('should return true for letters with spaces', () => {
        expect(isLetters('Hello World')).toBe(true);
        expect(isLetters('a b c')).toBe(true);
    });

    it('should return false for strings with numbers', () => {
        expect(isLetters('Hello123')).toBe(false);
        expect(isLetters('abc 123')).toBe(false);
    });

    it('should return false for strings with special characters', () => {
        expect(isLetters('Hello!')).toBe(false);
        expect(isLetters('abc@xyz')).toBe(false);
        expect(isLetters('a_b_c')).toBe(false);
    });

    it('should return false for empty string', () => {
        expect(isLetters('')).toBe(false);
    });

    it('should return false for strings with only spaces', () => {
        expect(isLetters('   ')).toBe(false);
    });
});
