import {
    isSupportedFileSizes
} from './utils';
import { describe, it, expect } from 'vitest';
/**
 * Why .js tests? 
 * It's a lazy work-a-round for Typescript to mock up the size property onto a File blob object.
 */
describe('File Upload Utils: isSupportedFileSizes', () => {

    it('should return true if all file sizes are smaller than MAX_SIZE (50mb).', () => {
        const files = [ { size: 124}, {size: 123}, { size: 456}];
        expect(isSupportedFileSizes(files)).toBeTruthy();
    });

    it('should return true if the array is empty', () => {
        const files= [];
        expect(isSupportedFileSizes(files)).toBeTruthy();
    });

    it('should return false if one file exceeds MAX_SIZE (50mb).', () => {
        const files = [ {size: 234234}, {size: 99999999999}, { size: 22}];
        expect(isSupportedFileSizes(files)).toBeFalsy();
    });
});