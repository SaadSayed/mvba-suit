import { describe, it, expect } from "vitest";
import { createSpaceBeforeCapitalLetter } from "../createSpaceBeforeCapitalLetter";

describe("createSpaceBeforeCapitalLetter", () => {
    it("adds space before a single capital letter", () => {
        expect(createSpaceBeforeCapitalLetter("helloWorld")).toBe("hello World");
    });

    it("returns the same string if no capital letter follows a lowercase", () => {
        expect(createSpaceBeforeCapitalLetter("Hello")).toBe("Hello");
        expect(createSpaceBeforeCapitalLetter("test")).toBe("test");
    });

    it("handles consecutive capital letters correctly", () => {
        expect(createSpaceBeforeCapitalLetter("getHTTPResponse")).toBe("get HTTPResponse");
    });

    it("handles empty string", () => {
        expect(createSpaceBeforeCapitalLetter("")).toBe("");
    });

    it("handles string with numbers", () => {
        expect(createSpaceBeforeCapitalLetter("version2Update")).toBe("version2 Update");
    });

    it("handles string with special characters", () => {
        expect(createSpaceBeforeCapitalLetter("hello$World")).toBe("hello$ World");
    });
});
