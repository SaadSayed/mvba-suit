import { formatAddressAsString } from "../formatAddressAsString";
import { IBaseAddress } from "../../../interfaces/IAddress";
import {  describe, it, expect } from 'vitest';

describe("App Utilities formatAddressAsString", () => {
    it("should format address as string", () => {
        const address: IBaseAddress = {
            street: "123 Main St",
            city: "Anytown",
            state: { value: "tx", label: "Texas"},
            zipCode: "12345",
            zipPlus: "6789",
        };
        const expected = "123 Main St, Anytown, TX 12345-6789";

        // Act
        const actual = formatAddressAsString(address);

        // Assert
        expect(actual).toEqual(expected);
    });


    it("should format address with missing state", () => {
        const address: IBaseAddress = {
            street: "123 Main St",
            city: "Anytown",
            zipCode: "12345",
            zipPlus: "6789",
    
        };
        const expected = "123 Main St, Anytown, 12345-6789";

        // Act
        const actual = formatAddressAsString(address);

        // Assert
        expect(actual).toEqual(expected);
    });

    it("should format address with missing city", () => {
        const address: IBaseAddress = {
            street: "123 Main St",
            state: { value: "tx", label: "Texas"},
            zipCode: "12345",
            zipPlus: "6789"
        };
        const expected = "123 Main St, TX 12345-6789";

        // Act
        const actual = formatAddressAsString(address);

        // Assert
        expect(actual).toEqual(expected);
    });

    it("should format address with missing Street as string", () => {
        const address: IBaseAddress = {
            city: "Anytown",
            state: { value: "tx", label: "Texas"},
            zipCode: "12345",
            zipPlus: "6789"
        };
        const expected = "Anytown, TX 12345-6789";

        // Act
        const actual = formatAddressAsString(address);

        // Assert
        expect(actual).toEqual(expected);
    });

    it("should format address with missing street and city as string", () => {
        const address: IBaseAddress = {
            state: { value: "tx", label: "Texas"},
            zipCode: "12345",
            zipPlus: "6789"
        };
        const expected = "TX 12345-6789";

        // Act
        const actual = formatAddressAsString(address);

        // Assert
        expect(actual).toEqual(expected);
    });

    it("should format address with missing zip plus as string", () => {
        const address: IBaseAddress = {
            street: "123 Main St",
            city: "Anytown",
            state: { value: "tx", label: "Texas"},
            zipCode: "12345",
       
        };
        const expected = "123 Main St, Anytown, TX 12345";

        // Act
        const actual = formatAddressAsString(address);

        // Assert
        expect(actual).toEqual(expected);
    });

    it("should format address with missing zip code as string", () => {
        const address: IBaseAddress = {
            street: "123 Main St",
            city: "Anytown",
            state: { value: "tx", label: "Texas"},
            zipPlus: "6789"  // <-- This should be ignored when zipCode is null
        };
        const expected = "123 Main St, Anytown, TX "; // <-- extra space. This is ok.

        // Act
        const actual = formatAddressAsString(address);

        // Assert
        expect(actual).toEqual(expected);
    });
});