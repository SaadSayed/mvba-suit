import { isArray } from "../isArray";
import {  describe, it, expect } from 'vitest';

describe("utilities:isArray", ()  => {
    it("should return true for an array", () => {
        const arr = [ 1, 2, 3, ];
        expect(isArray(arr)).toBeTruthy();
    });
    it("should return false for an object", () => {
        const arr = { key: '1', value: "one"}
        expect(isArray(arr)).toBeFalsy();
    });
    it("should return false for a stringt", () => {
        const arr = 'arr'
        expect(isArray(arr)).toBeFalsy();
    });
    it("should return false for a number", () => {
        const arr = 123
        expect(isArray(arr)).toBeFalsy();
    });
    it("should return false for a null", () => {
        const arr = null;
        expect(isArray(arr)).toBeFalsy();
    });
    it("should return false for a undefined", () => {
        const arr = undefined;
        expect(isArray(arr)).toBeFalsy();
    });
})