import { transformNewspaperModelToNewspaper } from "../utils";
import { IAddress } from "../../../../interfaces/IAddress";
import { describe, it, expect } from "vitest";
import { NEWSPAPER_LIST } from "../../../../../mocks/referencePages/newspapers/constants/NEWSPAPER_LIST";

describe("Newspaper transformers", () => {
    const API_NEWSPAPER = NEWSPAPER_LIST.Items[0];
    const newspaper = transformNewspaperModelToNewspaper(API_NEWSPAPER);
    it("should have a county. ", () => {
        expect(newspaper.county).toBeDefined();
        expect(newspaper.county?.value).toBe(API_NEWSPAPER.County.Key);
        expect(newspaper.county?.label).toBe('Anderson');
    });
    it("should have a name: ", () => {
        expect(newspaper.name).toBeDefined();
        expect(newspaper.name).toBe('Palestine Herald Press');
    });
    it("should have publication day: ", () => {
        expect(newspaper.publicationDay).toBeDefined();
        expect(newspaper.publicationDay).toBe('Sunday');
    });
    it("should return an IAddress Type for Address", () => {
        expect(newspaper.address).toBeDefined();
        expect(newspaper.address).toEqual<IAddress>({
                careOf: '',
                city: 'Palestine',
                state: { value: 'tx', label: "Texas"},
                street: 'PO Box 379',
                zipCode: '75802',
                zipPlus: '0379',
                singleLineAddress: 'PO Box 379, Palestine, TX 75802-0379'
        });
    });
})