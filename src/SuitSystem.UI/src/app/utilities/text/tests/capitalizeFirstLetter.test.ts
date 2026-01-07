import { capitalizeFirstLetter } from "../capitalizeFirstLetter";
import {  describe, it, expect } from 'vitest';

describe("Capitalize First Letter function ", () => {
    it("should capitalize the first letter in a string", () => {
        const str = capitalizeFirstLetter("matt");
        expect(str).toEqual("Matt")
    });
    it("should capitalize non english strings", () => {
       const str = capitalizeFirstLetter("𐐶𐐲𐑌𐐼𐐲𐑉");
       expect(str).toEqual("𐐎𐐲𐑌𐐼𐐲𐑉")
    });
    it("should return the same string for non letters", () => {
        const str = capitalizeFirstLetter("12345");
        expect(str).toEqual("12345")
    })
})