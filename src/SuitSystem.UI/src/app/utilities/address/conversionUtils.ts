import { ReactAccumailAddressResponseModel } from '../../../TypeScript/ReactAccumailAddressResponseModel';
import { ReactUsAddressModel } from '../../../TypeScript/ReactUsAddressModel';
import { IAddress, IBaseAddress } from '../../interfaces/IAddress';
import { findListOption } from '../listOption/findListOption';
import { formatInternationalAddressAsString } from './formatAddressAsString';
import { COUNTRY_LIST } from '../../constants/COUNTRY_LIST';
import { NORTH_AMERICAN_STATE_LIST } from '../../constants/NORTH_AMERICA_STATE_LIST';
import { APIKeyAndDescriptionToListOption } from '../listOption/APIKeyAndDescriptionToListOption';


// This interface was removed from the API. This is a temporry fix. 
export interface ReactGlobalAddressModel {
    CareOf: string | null;
    City: string;
    CountryIdentifier: string;
    PostalCode: string;
    StateKey: string;
    Street: string;
    ZipCode: string;
    ZipPlus: string;
}

// This interface was removed from the API. This is a temporry fix. 
export interface ReactGlobalAddressModelWithCounty {
    CareOf: string | null;
    City: string;
    CountryIdentifier: string;
    CountyName: string;
    PostalCode: string;
    StateKey: string;
    Street: string;
    ZipCode: string;
    ZipPlus: string;

}



// Type Guard for ReactAccumailAddressResponseModel
function isAccumailAddressType(address: ReactAccumailAddressResponseModel | ReactUsAddressModel): address is ReactAccumailAddressResponseModel {
    return (address as ReactAccumailAddressResponseModel)?.CountyName !== undefined;
}

function isGlobalAddressModelWithCounty(address: ReactGlobalAddressModel | ReactGlobalAddressModelWithCounty): address is ReactGlobalAddressModelWithCounty {
    return (address as ReactGlobalAddressModelWithCounty).CountyName !== undefined;
}

// NOTE: The only difference between AddressResponseModel and ReactAddressModel is that AddressResponseModel has an Alert prop.   
export function APIToAddress(
    address: ReactAccumailAddressResponseModel | ReactUsAddressModel | null | undefined

): IAddress {
    const careOf = address?.CareOf ?? '';
    const city = address?.City ?? '';
    const street = address?.Street ?? '';
    const state = APIKeyAndDescriptionToListOption(address?.State);
    const zipCode = address?.ZipCode ?? '';
    const zipPlus = address?.ZipPlus ?? '';
    const singleLineAddress = formatInternationalAddressAsString({
        careOf, city, state, street, zipCode, zipPlus
    });
    if (address && isAccumailAddressType(address)) {
        return {
            careOf,
            city,
            county: address.CountyName, //findListOption(address.CountyName, COUNTY_LIST),
            state,
            street,
            zipCode,
            zipPlus,
            singleLineAddress
        }
    } else {
        return {
            careOf,
            city,
            state,
            street,
            zipCode,
            zipPlus,
            singleLineAddress,
        }
    }
}

export function convertInternationalAddressToAddress(
    address: ReactGlobalAddressModel | ReactGlobalAddressModelWithCounty
): IAddress {
    const careOf = address.CareOf ?? '';
    const city = address.City;
    const street = address.Street;
    const state = address.StateKey ? findListOption(address.StateKey, NORTH_AMERICAN_STATE_LIST) : undefined;
    const zipCode = address.ZipCode ?? '';
    const zipPlus = address.ZipPlus ?? '';
    // TODO update API to return key-value type object.
    const country = findListOption( address.CountryIdentifier, COUNTRY_LIST);
   
    const postalCode = address.PostalCode ?? '';
    const singleLineAddress = formatInternationalAddressAsString({
        careOf, city, state, street, zipCode, zipPlus
    });
    if (isGlobalAddressModelWithCounty(address)) {
        return {
            careOf,
            city,
            country,
            county: address.CountyName, // findListOption(address.CountyName, COUNTY_LIST),
            state,
            street,
            zipCode,
            zipPlus, 
            postalCode,
            singleLineAddress
        }

    } else {
        return {
            careOf,
            city,
            country,
            state,
            street,
            zipCode,
            zipPlus,
            postalCode,
            singleLineAddress  
        }
    }
}

export function convertAddressModelToBaseAddress(address: ReactGlobalAddressModel | ReactGlobalAddressModelWithCounty): IBaseAddress { 
    return {
        city: address.City ?? undefined,
        street: address.Street ?? undefined,
        state: address.StateKey ? findListOption(address.StateKey, NORTH_AMERICAN_STATE_LIST) : undefined,
        postalCode: address.PostalCode ?? undefined,
        zipCode: address.ZipCode ?? undefined,
        zipPlus: address.ZipPlus ?? undefined,
        // country: address.CountryIdentifier
    }
}

export function convertAddresModelToAddress(address: ReactGlobalAddressModel | ReactGlobalAddressModelWithCounty): IAddress {
    const baseAddress = convertAddressModelToBaseAddress(address);
    const singleLIne = formatInternationalAddressAsString(baseAddress);
    const { city, street, state, postalCode, zipCode, zipPlus, country } = baseAddress;
  
    return {
        city,
        street,
        state,
        postalCode,
        zipCode,
        zipPlus,
        country,
        careOf: address.CareOf ?? undefined,
        singleLineAddress: singleLIne,
    }
}
