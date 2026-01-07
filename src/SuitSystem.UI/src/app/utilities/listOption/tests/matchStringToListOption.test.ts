
import { matchStringToListOption } from "../matchStringToListOption";
import {  describe, it, expect } from 'vitest';

const CO_PLAINTIFF_TYPES = [
    {
        "label": "Municipality",
        "value": "1"
    },
    {
        "label": "Property Owners' Association",
        "value": "2"
    },
    {
        "label": "Water District",
        "value": "3"
    }
]


describe("utilities:matchStringToListOption", () => {
    it("should return Municipality type given string 'Type: Municipality'", () => {
        const str = "Type: Municipality";
        const listOption = matchStringToListOption(str, CO_PLAINTIFF_TYPES);
        expect(listOption?.label).toBe("Municipality");
    });
    it("should return Municipality type given string 'Type: Water District'", () => {
        const str = "Type: Water District";
        const listOption = matchStringToListOption(str, CO_PLAINTIFF_TYPES);
        expect(listOption?.label).toBe("Water District");
    });
});