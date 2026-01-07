import { formatPhoneNumber } from "../formatPhoneNumber";
import {  describe, it, expect } from 'vitest';

describe("Utilitities: formatPhoneNumber", () => {
    it("should return empty string if phone number is empty", () => {
        const phoneNumber = "";
        const formatted = formatPhoneNumber(phoneNumber);
        expect(formatted).toEqual("");
    });

    it("should return ten digit number with '-'  and parens", () => {
        const phoneNumber = "5038631585";
        const formatted = formatPhoneNumber(phoneNumber);
        expect(formatted).toEqual("(503) 863-1585");
    });

    it("should return ten digit number with extension", () => {
        const phoneNumber = "5038631585";
        const extension = "1234";
        const formatted = formatPhoneNumber(phoneNumber, extension);
        expect(formatted).toEqual("(503) 863-1585 ext. 1234");
    });

    it("should remove the country code.", () => {
        const phoneNumber = "15038631585";
        const formatted = formatPhoneNumber(phoneNumber);
        expect(formatted).toEqual("(503) 863-1585");
    });

    it("should remove the country code even for an invalid number: 15125555555.", () => {
        const phoneNumber = "15125555555";
        const formatted = formatPhoneNumber(phoneNumber);
        expect(formatted).toEqual("(512) 555-5555");
    });
});