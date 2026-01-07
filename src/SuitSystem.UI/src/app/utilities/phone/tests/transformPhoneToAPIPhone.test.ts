import { ReactPhoneModel } from "../../../../TypeScript/ReactPhoneModel";
import { transformPhoneToAPIPhone } from "../transformPhoneToAPIphone";
import {  describe, it, expect } from 'vitest';

describe("Utilitities: transformPhoneToAPIPhone", () => {
    it("should return empty string if phone number is empty", () => {
        const number = "";
        const extension = "";
        const apiPhone = transformPhoneToAPIPhone(number, extension);
        expect(apiPhone.Number).toEqual('');
        expect(apiPhone.Extension).toEqual('');
    });
    
    it('should return a ReactPhonemModel type', () => {
        const number = "5128631585";
        const extension = "1234";
        const apiPhone = transformPhoneToAPIPhone(number, extension);
        expect(apiPhone).toStrictEqual<ReactPhoneModel>({
            Number: '5128631585',
            Extension: '1234'
        });
    });

    it('should return a ReactPhonemModel with digits only when given formatted numbers ', () => {
        const number = "1 (512) 863 - 1585";
        const extension = "1234";
        const apiPhone = transformPhoneToAPIPhone(number, extension);
        expect(apiPhone).toStrictEqual<ReactPhoneModel>({
            Number: '5128631585',
            Extension: '1234'
        });
    });
})