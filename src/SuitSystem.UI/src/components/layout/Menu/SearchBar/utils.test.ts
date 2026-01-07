import { convertSearchTypeToPlaceholder } from "./utils";
import { SearchTypes } from "./interfaces";
import {  describe, it, expect } from 'vitest';

describe("SearchBar utils", () => {
    it("should return Search Suits when searchType is case", () => {
        expect(convertSearchTypeToPlaceholder(SearchTypes.Suit)).toEqual("Search Suits");
    });
    it("should return Search Bankruptcy when searchType is bankruptcy", () => {
        expect(convertSearchTypeToPlaceholder(SearchTypes.Bankruptcy)).toEqual("Search Bankruptcy");
    });
    it("should return Search Sales when searchType is sale", () => {
        expect(convertSearchTypeToPlaceholder(SearchTypes.Sale)).toEqual("Search Sales");
    });
    it("should return Search Settings when searchType is setting", () => {
        expect(convertSearchTypeToPlaceholder(SearchTypes.Setting)).toEqual("Search Settings");
    });
});