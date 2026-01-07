import { describe, it, expect } from 'vitest';
import { replaceHyphensWithSpaces } from '../replaceHyphensWithSpaces';

describe('replaceHyphensWithSpaces', () => {
    it('replaces single hyphen with space', () => {
        expect(replaceHyphensWithSpaces('hello-world')).toBe('hello world');
    });

    it('replaces multiple hyphens with spaces', () => {
        expect(replaceHyphensWithSpaces('a-b-c-d')).toBe('a b c d');
    });

    it('returns the same string if no hyphens', () => {
        expect(replaceHyphensWithSpaces('hello world')).toBe('hello world');
    });

    it('handles empty string', () => {
        expect(replaceHyphensWithSpaces('')).toBe('');
    });

    it('handles string with only hyphens', () => {
        expect(replaceHyphensWithSpaces('---')).toBe('   ');
    });

    it('handles hyphens at the start and end', () => {
        expect(replaceHyphensWithSpaces('-start-end-')).toBe(' start end ');
    });

    it('handles consecutive hyphens', () => {
        expect(replaceHyphensWithSpaces('a--b')).toBe('a  b');
    });
});
