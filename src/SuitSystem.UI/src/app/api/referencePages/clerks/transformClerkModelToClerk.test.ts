import { describe, it, expect } from 'vitest';
import { CLERKS_LIST } from '../../../../mocks/referencePages/clerks/constants/CLERKS_LIST';
import { transformClerkModelToClerk } from './transformClerkModelToClerk';
import { ClerkModel } from '../../../../TypeScript/ClerkModel';
import { IAddress } from '../../../interfaces/IAddress';
import { IListOption } from '../../../interfaces/IListOption';
import { IPhone } from '../../../interfaces/IPhone';

describe('transformClerkModelToClerk', () => {
    const CLERK = CLERKS_LIST.Items[0];
    const clerk = transformClerkModelToClerk(CLERK as any as ClerkModel);
    it('should return an IAddress type ', () => {
        expect(clerk.address).toBeDefined();
        expect(clerk.address).toStrictEqual<IAddress>({
            careOf: '',
            city: 'Palestine',
            state: { value: 'tx', label: 'Texas' },
            street: '500 N Church St., Rm 10',
            zipCode: '75801',
            zipPlus: '2913',
            singleLineAddress:
                '500 N Church St., Rm 10, Palestine, TX 75801-2913'
        });
    });
    it('should return a IListOption clerkType', () => {
        expect(clerk.clerkType).toBeDefined();
        expect(clerk.clerkType).toStrictEqual<IListOption>({
            label: 'County Clerk',
            value: 'County Clerk'
        });
    });
    it('should return a IListOption county', () => {
        expect(clerk.county).toBeDefined();
        expect(clerk.county).toStrictEqual<IListOption>({
            label: 'Anderson',
            value: 'Anderson'
        });
    });
    it('should return a IListOption courtesyTitle', () => {
        expect(clerk.courtesyTitle).toBeDefined();
        expect(clerk.courtesyTitle).toStrictEqual<IListOption>({
            label: 'Mr.',
            value: 'Mr.'
        });
    });
    it('should return a IPhone phone', () => {
        expect(clerk.fax).toBeDefined();
        expect(clerk.fax).toStrictEqual<IPhone>({
            extension: '',
            formattedNumber: '(903) 723-4625',
            number: '9037234625',
            uri: 'tel:+19037234625'
        });
    });
    it('should return a IPhone fax', () => {
        expect(clerk.fax).toBeDefined();
        expect(clerk.fax).toStrictEqual<IPhone>({
            extension: '',
            number: '9037234625',
            formattedNumber: '(903) 723-4625',
            uri: 'tel:+19037234625'
        });
    });
    it('should return a string lastUpdatedBy', () => {
        expect(clerk.lastUpdatedBy).toBeDefined();
    });
});
