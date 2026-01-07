import { isNonEmptyString } from '../isNotEmptyString';
import {  describe, it, expect } from 'vitest';

describe('isNotEmptyString', () => {
    it("should return true if the value is not empty", () => {
        expect(isNonEmptyString("test")).toBe(true);
    });
    it("should return false if the value is empty", () => {
        expect(isNonEmptyString("")).toBe(false);
    });
    it("should return false if the value is null", () => {
        expect(isNonEmptyString(null)).toBe(false);
    });
    it("should return false if the value is undefined", () => {
        expect(isNonEmptyString(undefined)).toBe(false);
    });
});