import { describe, it, expect } from 'vitest';
import { removeTheLastLetterS } from '../removeLastLetterS';

describe('removeTheLastLetterS', () => {
    it('removes the last letter "s" from a string ending with "s"', () => {
        expect(removeTheLastLetterS('cats')).toBe('cat');
        expect(removeTheLastLetterS('bus')).toBe('bu');
        expect(removeTheLastLetterS('class')).toBe('clas');
    });

    it('returns the original string if it does not end with "s"', () => {
        expect(removeTheLastLetterS('cat')).toBe('cat');
        expect(removeTheLastLetterS('dog')).toBe('dog');
        expect(removeTheLastLetterS('apple')).toBe('apple');
    });

    it('handles empty strings', () => {
        expect(removeTheLastLetterS('')).toBe('');
    });
});
