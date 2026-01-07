import { removeConsecutiveSpaces } from "../removeConsecutiveSpaces";
import {  describe, it, expect } from 'vitest';

describe("app:utilities:text:removeConsecutiveSpaces", () => {
    it("should remove space in the middle", () => {
        const input = "John       Doe ";
        const result = removeConsecutiveSpaces(input);
        expect(result).toBe("John Doe");
    });
    it("should remove mutliple spaces in the middle", () => {
        const input = "John       Doe      Jordan";
        const result = removeConsecutiveSpaces(input);
        expect(result).toBe("John Doe Jordan");
    });
    it("should remove mutliple spaces in the middle and trim the ends", () => {
        const input = "   John       Doe      Jordan    ";
        const result = removeConsecutiveSpaces(input);
        expect(result).toBe("John Doe Jordan");
    });
    it("should not remove single spaces", () => {
        const input = "John Doe Jordan";
        const result = removeConsecutiveSpaces(input);
        expect(result).toBe("John Doe Jordan");
    });
    it("should not remove non space chars", () => {
        const input = "JohnDoeJordan";
        const result = removeConsecutiveSpaces(input);
        expect(result).toBe("JohnDoeJordan");
    });
});