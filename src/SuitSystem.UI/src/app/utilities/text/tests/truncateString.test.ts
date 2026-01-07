import { truncateString } from "../truncateString";
import {  describe, it, expect } from 'vitest';

describe("app:utilities:trunctateString", () => {
    it("should return a string with a length of 10 by default", () => {
        const string = "This-is-a-test-string";
        const result = truncateString(string);
        expect(result).toBe("This-is...");
    });
    it("should return a string with a length of 13", () => {
        const string = "This-is-a-test-string";
        const result = truncateString(string, 13);
        expect(result).toBe("This-is-a-...");
    });
});