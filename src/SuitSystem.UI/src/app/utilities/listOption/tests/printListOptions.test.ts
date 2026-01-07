import { printListOptions } from "../printListOptions";
import {  describe, it, expect } from 'vitest';

describe("utilities:printListOptions", () => {
    it("should return a string of comma separated list options", () => {
        const list = [
            { label: "apple", value: "1" },
            { label: "banana", value: "2" },
            { label: "orange", value: "3" },
        ];
        const result = printListOptions(list);
        expect(result).toBe("apple, banana and orange");
    });
    it("should return only the word 'and' for a list of 2", () => {
        const list = [
            { label: "apple", value: "1" },
            { label: "banana", value: "2" },
        ];
        const result = printListOptions(list);
        expect(result).toBe("apple and banana");
    });
    it("should return only the word 'and' for a list of 1", () => {
        const list = [{ label: "apple", value: "1" }];
        const result = printListOptions(list);
        expect(result).toBe("apple");
    });
});