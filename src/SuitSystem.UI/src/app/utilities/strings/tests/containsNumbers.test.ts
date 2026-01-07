import {  describe, it, expect } from 'vitest';
import { containsNumbers } from '../containsNumbers';

describe('containsNumbers', () => {
    it('should return true for strings containing numbers', () => {
        expect(containsNumbers('abc123')).toBe(true);
        expect(containsNumbers('123')).toBe(true);
        expect(containsNumbers('abc')).toBe(false);
    });
});