import { formatAsCurrency } from "../formatAsCurrency";
import { describe, it, expect } from "vitest";

describe("formatAsCurrency", () => {
    it("formats a number as USD currency", () => {
        expect(formatAsCurrency(1234.56)).toBe("$1,234.56");
    });

    it("formats a string number as USD currency", () => {
        expect(formatAsCurrency("1234.56")).toBe("$1,234.56");
    });

    it("formats zero correctly", () => {
        expect(formatAsCurrency(0)).toBe("$0.00");
    });

    it("formats negative numbers correctly", () => {
        expect(formatAsCurrency(-1234.56)).toBe("-$1,234.56");
    });

    it("formats integer values", () => {
        expect(formatAsCurrency(1000)).toBe("$1,000.00");
    });

    it("formats string integer values", () => {
        expect(formatAsCurrency("1000")).toBe("$1,000.00");
    });

    it("formats small decimal values", () => {
        expect(formatAsCurrency(0.99)).toBe("$0.99");
    });

    it("formats large numbers", () => {
        expect(formatAsCurrency(1000000)).toBe("$1,000,000.00");
    });

    it("returns NaN formatted if input is not a number", () => {
        expect(formatAsCurrency("abc")).toBe("$NaN");
    });
});
