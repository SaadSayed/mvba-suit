import { IAddress } from "../../../../app/interfaces/IAddress";

// TOOD: Figure out how to mock this.
export const TEST: IAddress = {
    street: '1234 Main Street',
    city: 'Anytown',
    state: { value: 'CA', label: 'California' },
    county: 'Orange',
    zipCode: '12345',
    zipPlus: '1234',
    singleLineAddress: '1234 Main Street Anytown CA 12345-1234'
};
