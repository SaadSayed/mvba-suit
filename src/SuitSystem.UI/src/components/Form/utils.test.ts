import { convertKeyValueToListOption, convertDropDownListItemModelToListOption } from './utils';
import { describe, it, expect} from "vitest";
import { KeyValue } from "../../TypeScript/KeyValue";
import { DropDownListItemModel } from '../../TypeScript/DropDownListItemModel';
import { IListOption } from "../../app/interfaces/IListOption";
import { isValidDate, isDateType, getValidDate } from './utils';
/**
 * TODO: This interface needs cleanup.
 * The logged response object is missing several required properties.
 * Temp fix: casting KeyValue[] as any then to expected object type.
 *  ID is expected to be a number but the logged object was a string.
 */
describe('iMPACT Form Builder (React-Hook-Form) utilities: convertKeyValueToListOption()', () => {
    const listModel = [
        { Id: 1, Value: 'One',  KeyValue: 'd', HasId: true, HasKey: false, Key: '', Description: '', Selected: null, DisplayOrderNumber: '', Required: '', Disabled: false} as any as  KeyValue
    ] // LITIGATION_EDIT.CourtNumber.Values as any as KeyValue[];
    const listOptions = convertKeyValueToListOption(
        listModel
    );

    it('should create an IListOption[] of the same length as  DropDownListItemModel[]', () => {
        // Both lists should be the same size; 
        expect(listModel.length).toEqual(listOptions.length);
    });

    it("should map KeyValue 'Id when Key is null' to IListOption 'value'. ", () => {
        for (let i=0; i< listModel.length; i++) {
            // Check that the IListOption[] 'value' contains DropDownListItemModel[] 'Id'
            let result = listOptions.filter((option) => option.value === `${listModel[i].Id}`);
            expect(result[0]).toBeDefined();
        }
    }); 

    it("should map KeyValue 'Value' to IListOption 'label'. ", () => {
        for (let i=0; i< listModel.length; i++) {
            // Check that the IListOption[] 'value' contains DropDownListItemModel[] 'Key'
            let result = listOptions.filter((option) => option.label === listModel[i].Value);
            expect(result[0]).toBeDefined();
        }
    });
});


describe('iMPACT Form Builder (React-Hook-Form) utilities: convertKeyValueToListOption()', () => {
    const listModel = [ { Key: '1', Value: "one" }] as any as DropDownListItemModel[];
    const listOptions: IListOption[] = convertDropDownListItemModelToListOption(
        listModel
    );

    it('should create an IListOption[] of the same length as  DropDownListItemModel[]', () => {
        // Both lists should be the same size; 
        expect(listModel.length).toEqual(listOptions.length);
    });

    it("should map KeyValue 'Key' to IListOption 'value'. ", () => {
        for (let i=0; i< listModel.length; i++) {
            // Check that the IListOption[] 'value' contains DropDownListItemModel[] 'Key'
            let result = listOptions.filter((option) => option.value === listModel[i].Key);
            expect(result[0]).toBeDefined();
        }
    });

    it("should map KeyValue 'Value' to IListOption 'label'. ", () => {
        for (let i=0; i< listModel.length; i++) {
            // Check that the IListOption[] 'value' contains DropDownListItemModel[] 'Key'
            let result = listOptions.filter((option) => option.label === listModel[i].Value);
            expect(result[0]).toBeDefined();
        }
    });
});

describe('DateType validation uitlity ', () => {
    it('should return true for a valid date object', () => {
        expect(isDateType(new Date())).toBeTruthy();
    });
    it('should return false for an invalid date object', () => {
        expect(isDateType(new Date('random-string'))).toBeFalsy();
    });
    it('should return false if given a date string', () => {
        expect(isDateType("2023-01-20T16:55:00.709Z")).toBeFalsy();
    });
});

describe('DateString validation uitlity ', () => {
    it('should return true for a valid date object', () => {
        expect(isValidDate(new Date())).toBeTruthy();
    });
    it('should return false for an invalid string', () => {
        expect(isValidDate('random-string')).toBeFalsy();
    });
    it('should return true for a valid date string', () => {
        expect(isValidDate("2022-11-10T08:00:00.000Z")).toBeTruthy();
    });
});

describe("getValidDate validation utility", () => {
    const DATE_STRING = "1976-12-25T00:05:32.000Z";
    it('should return an date object given a valid string', () => {
        expect(getValidDate(DATE_STRING)?.toISOString()).toEqual(new Date(DATE_STRING).toISOString());
    });
    it('should return a Date object when given a date object', () => {
        const d = new Date(DATE_STRING);
        expect(isValidDate(DATE_STRING)).toBeTruthy();
        expect(isDateType(d)).toBeTruthy();
        expect(getValidDate(d)?.toISOString()).toEqual(new Date(DATE_STRING).toISOString())
    });
    it('should return null for an invalid date string', () => {
        expect(getValidDate('random string')).toBeNull()
    });
    it('should return null if a date is undefined', () => {
        expect(getValidDate(undefined)).toBeNull();
    });
    it('should return null if a date is null', () => {
        expect(getValidDate(null)).toBeNull();
    });
});