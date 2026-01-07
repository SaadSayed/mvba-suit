import { transformDateStringToDate } from "../transformDateStringToDate";
import { describe, it, expect, vi } from "vitest";
import * as isValidDateStringModule from "../isValidDateString";
describe("transformDateStringToDate", () => {
    it("returns a Date object for a valid date string", () => {
        // Mock isValidDateString to return true
        vi.spyOn(isValidDateStringModule, "isValidDateString").mockReturnValue(true);
        const dateString = "2023-06-15";
        const result = transformDateStringToDate(dateString);
        expect(result).toBeInstanceOf(Date);
        expect(result?.toISOString().startsWith("2023-06-15")).toBe(true);
    });

    it("returns null for an invalid date string", () => {
        // Mock isValidDateString to return false
        vi.spyOn(isValidDateStringModule, "isValidDateString").mockReturnValue(false);
        const dateString = "invalid-date";
        const result = transformDateStringToDate(dateString);
        expect(result).toBeNull();
    });

    it("calls isValidDateString with the correct argument", () => {
        const spy = vi.spyOn(isValidDateStringModule, "isValidDateString").mockReturnValue(true);
        const dateString = "2022-01-01";
        transformDateStringToDate(dateString);
        expect(spy).toHaveBeenCalledWith(dateString);
    });

    it("returns null if dateString is empty", () => {
        vi.spyOn(isValidDateStringModule, "isValidDateString").mockReturnValue(false);
        const result = transformDateStringToDate("");
        expect(result).toBeNull();
    });

    it("returns a Date object for ISO date string", () => {
        vi.spyOn(isValidDateStringModule, "isValidDateString").mockReturnValue(true);
        const dateString = "2024-06-01T12:00:00Z";
        const result = transformDateStringToDate(dateString);
        expect(result).toBeInstanceOf(Date);
        expect(result?.toISOString()).toBe("2024-06-01T12:00:00.000Z");
    });
});
