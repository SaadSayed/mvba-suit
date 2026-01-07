import { ReactPhoneModel } from '../../../../TypeScript/ReactPhoneModel';
import { IPhone } from '../../../interfaces/IPhone';
import { APIToPhone, removeLeadingDigits, removeNonDigits } from '../conversionUtils';
import {  describe, it, expect } from 'vitest';

describe('Utilities:APIToPhone', () => {
    it("should convert a null phone model to a IPhone model with empty string values", () => {
        const phone = APIToPhone(null);

        expect(phone).not.toBeNull();
        expect(phone.number).not.toBeNull();
        expect(phone.extension).not.toBeNull();
        expect(phone.formattedNumber).not.toBeNull();
        expect(phone.uri).not.toBeNull();

        // Props should be empty strings 
        expect(phone.number).toBe("");
        expect(phone.extension).toBe("");
        expect(phone.formattedNumber).toBe("");
        expect(phone.uri).toBe("");
    });

    it("should convert an undefined phone model to a IPhone model with empty string values", () => {
        const phone = APIToPhone(undefined);

        expect(phone).not.toBeNull();
        expect(phone.number).not.toBeNull();
        expect(phone.extension).not.toBeNull();
        expect(phone.formattedNumber).not.toBeNull();
        expect(phone.uri).not.toBeNull();

        // Props should be empty strings 
        expect(phone.number).toBe("");
        expect(phone.extension).toBe("");
        expect(phone.formattedNumber).toBe("");
        expect(phone.uri).toBe("");
    });

    it("should convert a null phone model object to a IPhone model with empty string values", () => {
        // We have to cast this object to unknown because the compiler will complain about the properties being null.
        // However, the API sometimes sends null values for the properties.. 
        const APIPhone = {
            Number: null,
            Extension: null,
        } as unknown as ReactPhoneModel;

        const phone = APIToPhone(APIPhone);

        expect(phone.number).not.toBeNull();
        expect(phone.extension).not.toBeNull();
        expect(phone.formattedNumber).not.toBeNull();
        expect(phone.uri).not.toBeNull();

        // Props should be empty strings 
        expect(phone.number).toBe("");
        expect(phone.extension).toBe("");
        expect(phone.formattedNumber).toBe("");
        expect(phone.uri).toBe("");
    });

    it("should convert a phone model with a number", () => {
        const APIPhone = {
            Number: '2024561111',
            Extension: null,
        } as unknown as ReactPhoneModel;
        const phone = APIToPhone(APIPhone);
        expect(phone.number).toBe("2024561111");
    });
    it("should convert a phone model with an extension", () => {
        const APIPhone = {
            Number: '2024561111',
            Extension: '123',
        } as unknown as ReactPhoneModel;
        const phone = APIToPhone(APIPhone);
        expect(phone.extension).toBe("123");
    });
    it("should convert a phone model with a formatted number", () => {
        const APIPhone = {
            Number: '2024561111',
            Extension: null,
        } as unknown as ReactPhoneModel;
        const phone = APIToPhone(APIPhone);
        expect(phone.formattedNumber).toBe("(202) 456-1111");
    });
    it("should convert a phone model with a formatted number with extension", () => {
        const APIPhone: ReactPhoneModel = {
            Number: '2024561111',
            Extension: '123',
        } 
        const phone = APIToPhone(APIPhone);
        expect(phone.formattedNumber).toBe("(202) 456-1111 ext. 123");
    });
    it("should convert a phone model with a formatted number with a uri", () => {
        const APIPhone = {
            Number: '2024561111',
            Extension: null,
        } as unknown as ReactPhoneModel;
        const phone = APIToPhone(APIPhone);
        expect(phone.uri).toBe("tel:+12024561111");
    });
    it("should convert phone model to a IPhone model", () => {
        const APIPhone: ReactPhoneModel = {
            Number: '2024561111',
            Extension: '123',
        } 
        const phone = APIToPhone(APIPhone);
        expect(phone).toStrictEqual<IPhone>({
            number: '2024561111',
            extension: '123',
            formattedNumber: '(202) 456-1111 ext. 123',
            uri: 'tel:+12024561111;ext=123'
        });
    });
    it("should remove extra characters and digits for the number.", () => {
        const APIPhone = {
            Number: '1 - (512) - 555 - 4545',
            Extension: null,
        } as unknown as ReactPhoneModel;
        const formatted = APIToPhone(APIPhone);
        expect(formatted.number).toEqual("5125554545");
    });
});

describe("Utilities:removeLeadingDigits", () => {
    it("should return same string as given if length is 10.", () => {
        const phoneNumber = "5155554444";
        const result = removeLeadingDigits(phoneNumber);
        expect(result).toBe('5155554444');
    });
    it("should return last 10 digits of a string if length is greater than 10.", () => {
        const phoneNumber = "15155554444";
        const result = removeLeadingDigits(phoneNumber);
        expect(result).toBe("5155554444");
    });
    it("should return last 10 digits of a string if length is greater than 10 and contains (+) characters.", () => {
        const phoneNumber = "+15155554444";
        const result = removeLeadingDigits(phoneNumber);
        expect(result).toBe("5155554444");
    });
})

describe("Utilities:removeNonDigits", () => {
    it("should return same string as given if string contains no non-digits.", () => {
        const phoneNumber = "5155554444";
        const result = removeNonDigits(phoneNumber);
        expect(result).toBe('5155554444');
    });

    it("should return only digits of a string if string contains non-digits.", () => {
        const phoneNumber = "5155554444abc";
        const result = removeNonDigits(phoneNumber);
        expect(result).toBe('5155554444');
    });

    it("should return only digits of a string if string contains non-digits.", () => {
        const phoneNumber = "(512) 678 - 4545";
        const result = removeNonDigits(phoneNumber);
        expect(result).toBe('5126784545');
    });
});