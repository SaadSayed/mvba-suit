import { describe, it, expect } from "vitest";
import { formatNumber } from "../formatNumber";

describe("formatNumber", () => {
    it("formats numbers with commas correctly", () => {
        expect(formatNumber(1000)).toBe("1,000");
        expect(formatNumber(1000000)).toBe("1,000,000");
        expect(formatNumber(123456789)).toBe("123,456,789");
    });

    it("handles numbers less than 1000 without commas", () => {
        expect(formatNumber(999)).toBe("999");
        expect(formatNumber(0)).toBe("0");
        expect(formatNumber(12)).toBe("12");
    });

    it("handles negative numbers correctly", () => {
        expect(formatNumber(-1000)).toBe("-1,000");
        expect(formatNumber(-1234567)).toBe("-1,234,567");
    });

    it("handles strings that are numbers", () => {
        expect(formatNumber(Number("1000"))).toBe("1,000");
        expect(formatNumber(Number("1234567"))).toBe("1,234,567");
    });
});