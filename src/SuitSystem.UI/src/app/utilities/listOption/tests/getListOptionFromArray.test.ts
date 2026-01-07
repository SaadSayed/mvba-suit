import { findListOption } from '../findListOption';
import { COUNTY_LIST } from '../../../constants/COUNTY_LIST';
import {  describe, it, expect } from 'vitest';

describe('Utilities: SearchListOption', () => {
    it('should return undefined if item is not found in the array', () => {
        const item1 = { label: 'label', value: 'value' };
        const item2 = { label: 'label2', value: 'value2' };
        const array = [item1, item2];
        const result = findListOption('test', array);
        expect(result).toEqual(undefined);
    });

    it("should return undefiend if the 'what' is undefined", () => {
        const item = undefined;
        const item2 = { label: 'label2', value: 'value2' };
        const array = [ item2];
        const result = findListOption(item, array);
        expect(result).toEqual(undefined);    
    })

    it('should return the item if it is found as the label in the array', () => {
        const item1 = { label: 'label', value: 'value' };
        const item2 = { label: 'label2', value: 'value2' };
        const array = [item1, item2];
        const result = findListOption('label', array);
        expect(result).toEqual(item1);
    });
    it('should return the item if it is found as the value in the array', () => {
        const item1 = { label: 'label', value: 'value' };
        const item2 = { label: 'label2', value: 'value2' };
        const array = [item1, item2];
        const result = findListOption('value2', array);
        expect(result).toEqual(item2);
    });
    it('should return the county if it is found as the value in the array', () => {
        const item = {
            value: 'DeafSmith',
            label: 'Deaf Smith'
        };
        const result = findListOption(item.label, COUNTY_LIST);
        expect(result).toEqual(item);
    });
});
