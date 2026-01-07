import { getDomainIdFromURL } from "../getDomainIdFromURL";
import { describe, it, expect } from 'vitest';

describe("getDomainIdFromURL", () => {
    it("should extract domain ID from URL with numbers", () => {
        const url = "bankruptcy/1234/tracts/4532";
        const result = getDomainIdFromURL(url);
        expect(result).toBe("bankruptcy-tracts");
    });

    it("should handle URLs without numbers", () => {
        const url = "finance/reports/summary";
        const result = getDomainIdFromURL(url);
        expect(result).toBe("finance-reports-summary");
    });

    it("should handle URLs with leading and trailing slashes", () => {
        const url = "/sales/5678/data/91011/";
        const result = getDomainIdFromURL(url);
        expect(result).toBe("sales-data");
    });

    it("should return an empty string for URLs with only numbers", () => {
        const url = "1234/5678/91011";
        const result = getDomainIdFromURL(url);
        expect(result).toBe("");
    });

    it("should return an empty string for an empty URL", () => {
        const url = "";
        const result = getDomainIdFromURL(url);
        expect(result).toBe("");
    });
});