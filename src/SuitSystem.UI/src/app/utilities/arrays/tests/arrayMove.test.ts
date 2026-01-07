import { arrayMove } from "../arrayMove";
import {  describe, it, expect } from 'vitest';

describe("utilities:arrayMove", ()  => {
    it("for array [1, 2, 3, 4] move 3 to index zero", () => {
        const arr = [ 1, 2, 3, 4];
        const newArr = arrayMove(arr, 2, 0);
        expect(newArr).toEqual([3, 1, 2, 4]);
    });
    it("for and array of length 2 should return the original array when the move index is greater than one", () => {
        const arr = [1, 2];
        const newArr = arrayMove(arr, 1, 5);
        expect(newArr).toEqual([1, 2])
    });
})