import { describe, it, expect } from 'vitest';
import { capitalizeTitle } from '../capitalizeTitle';

describe("app:utilities:text:capitalizeTitle", () => {
    it("should capitalize the first letter of each word", () => {
        const input = "john doe jordan";
        const result = capitalizeTitle(input);
        expect(result).toBe("John Doe Jordan");
    });

    it("should handle single word", () => {
        const input = "john";
        const result = capitalizeTitle(input);
        expect(result).toBe("John");
    });

    it("should handle empty string", () => {
        const input = "";
        const result = capitalizeTitle(input);
        expect(result).toBe("");
    });

    it("should handle string with multiple spaces", () => {
        const input = "john   doe";
        const result = capitalizeTitle(input);
        expect(result).toBe("John   Doe");
    });

    it("should handle string with mixed case", () => {
        const input = "jOhN dOe";
        const result = capitalizeTitle(input);
        expect(result).toBe("JOhN DOe");
    });

    it("should handle string with special unicode code units", () => {
        // Simulate a string starting with a surrogate pair
        const input = "\uD800abc def";
        const result = capitalizeTitle(input);
        expect(result).toBe(input);
    });

    it("should handle string with punctuation", () => {
        const input = "john's car";
        const result = capitalizeTitle(input);
        expect(result).toBe("John's Car");
    });
});