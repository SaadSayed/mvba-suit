import {  describe, it, expect } from 'vitest';
import { getCurrentPageFromUrl } from '../getCurrentPageFromUrl';

/**
 * Unit tests for the getCurrentPageFromUrl utility function.
 */
describe("Utilities:getCurrentPageFromUrl", () => {
    it("should return the current page from a URL pathname with a single path segment", () => {
        const pathname = "/bankruptcy/116100985/participants";
        const currentPage = getCurrentPageFromUrl(pathname);
        expect(currentPage).toBe("Participants");
    });
    it('should return current page when the last path segment is an id', () => {
        const pathname = "/bankruptcy/116100985/participants/116101986";
        const currentPage = getCurrentPageFromUrl(pathname);
        expect(currentPage).toBe("Participants");
    });

})