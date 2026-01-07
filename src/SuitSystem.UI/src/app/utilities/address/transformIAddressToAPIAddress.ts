import { IAddress } from "../../interfaces/IAddress";
import Debug from "debug";
import { ReactGlobalAddressModelWithCounty } from "./conversionUtils";
const log = Debug("utilities:address:transformIAddressToAPIAddress")

export function transfromIAddressToAPIAddress(address: IAddress): ReactGlobalAddressModelWithCounty {
    log('address', address);
    return {
        CareOf: address.careOf ?? '',
        City: address.city ?? '',
        CountryIdentifier: address.country ? address.country.value : '',
        CountyName: address.county ? address.county : '',
        StateKey: address.state ? address.state.value : '',
        Street: address.street ?? '',
        ZipCode: address.zipCode ?? '',
        ZipPlus: address.zipPlus ?? '',
        PostalCode: address.postalCode ?? '',
    }
}