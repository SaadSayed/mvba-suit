import { describe, it, expect } from "vitest";
import { formatDate } from "../formatDate";

describe("formatDate", () => {
    const TEST_DATE = "2020-08-02T00:00:00-07:00"
    it("returns empty string if date is undefined", () => {
        expect(formatDate(undefined)).toBe("");
    });

    it("returns empty string if date is null", () => {
        expect(formatDate(null as any)).toBe("");
    });

    it("formats valid ISO date string with default format", () => {
        expect(formatDate(TEST_DATE)).toBe("8/2/2020");
    });

    it("formats valid ISO date string with custom format", () => {
        expect(formatDate(TEST_DATE, "yyyy-MM-dd")).toBe("2020-08-02");
    });

    it("returns empty string for invalid date string", () => {
        expect(formatDate("not-a-date")).toBe("");
    });

    it("formats Date object with default format", () => {
        expect(formatDate(new Date(TEST_DATE))).toBe("8/2/2020");
    });

    it("formats Date object with custom format", () => {
        expect(formatDate(new Date(TEST_DATE), "yyyy-MM-dd")).toBe("2020-08-02");
    });

    it("formats Date object initialized with specific date", () => {
        expect(formatDate(new Date(2024, 5, 1), "yyyy-MM-dd")).toBe("2024-06-01");
    });

    it("returns empty string for empty string input", () => {
        expect(formatDate("")).toBe("");
    });
});
