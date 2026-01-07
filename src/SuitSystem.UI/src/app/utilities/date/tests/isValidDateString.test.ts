import { isValidDateString } from '../isValidDateString';
import {  describe, it, expect } from 'vitest';

describe('Utilities:isValidDateString', () => {
    it("should return false for NaN", () => {
        expect(isValidDateString(NaN)).toBeFalsy();
    });
    it("should return false for null", () => {
        expect(isValidDateString(null)).toBeFalsy();
    });
    it("should return false for undefined", () => {
        expect(isValidDateString(undefined)).toBeFalsy();
    });
    it("should return false for empty string", () => {
        expect(isValidDateString("")).toBeFalsy();
    });
    it("should return false for a invalid strings like \/Date(1669878000000)\/", () => {
        expect(isValidDateString("\/Date(1669878000000)\/")).toBeFalsy();
    });
    it("should return false for invalid strings like 1669878000000", () => {
        expect(isValidDateString("1669878000000")).toBeFalsy();
    });
    it("should return true for a valid ISO string like 2022-10-31T09:00:00.594Z", () => {
        expect(isValidDateString("2022-10-31T09:00:00.594Z")).toBeTruthy();
    });
});