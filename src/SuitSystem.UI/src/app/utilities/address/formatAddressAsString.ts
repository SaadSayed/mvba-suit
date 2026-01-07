import { IAddress, IBaseAddress } from '../../interfaces/IAddress';
import { IListOption } from '../../interfaces/IListOption';

// We want to avoid priniting the address if it only cotains a state
export function doNotPrint(address?: IAddress | IBaseAddress): boolean {
    if (address && (address.street || address.city || address.zipCode)) {
        return false;
    } else {
        return true;
    }
}

export function printListItem(s?: string) {
    if (!s || s === '') {
        return '';
    } else {
        // return string with comma.
        return `${s}, `;
    }
}

export function printState(state?: IListOption) {
    if (state && state.label && state.value) {
        // Print state value IE: 'tx' as 'TX'
        return `${state.value.toUpperCase()} `;
    } else {
        return '';
    }
}

export function printZipCode(zipCode?: string, zipPlus?: string) {
    if (zipCode && zipCode !== '') {
        if (zipPlus && zipPlus !== '') {
            return `${zipCode}-${zipPlus}`;
        }
        return `${zipCode}`;
    } else {
        return '';
    }
}

// Print a standard inline US address.
export function formatAddressAsString(address: IBaseAddress): string {
    if (doNotPrint(address)) {
        return '';
    }
    return `${printListItem(address.careOf)}${printListItem(address.street)}${printListItem(address.city)}${printState(
        address.state
    )}${printZipCode(address.zipCode, address.zipPlus)}`;
}

/**
 * The API is a bit inconsistent in how it returns addresses.  This function will convert the API address to a standard address.
 * NOTE: a zip code is a type of postal code. However, US addresses come with a null Postal Code. 
 * The country identifier is often null as well. So we will use the zip code to determine if the address is US or not.
 * This will cause a potential issue for Phillipine addresses since they have a zip code but are not US addresses.
 */
export function formatInternationalAddressAsString(address: IAddress | IBaseAddress): string {
    if (doNotPrint(address)) {
        return '';
    }
    // Print a US address.
    else  if (address.country && address.country.value.toUpperCase() === 'US') {
        return formatAddressAsString(address);
    }
      // Make sure this isn't a Philipines address. They have a zip code but are not US addresses.
    else if (address.zipCode && !address.postalCode && address.country?.value.toUpperCase() !== 'PH') {
        return formatAddressAsString(address);
    }  
    // Print an international address. 
    else  if (address.postalCode) {
        return `${printListItem(address.careOf)}${printListItem(address.street)}${printListItem(address.city)}${printListItem(address.country?.label)}${printState(
            address.state
        )}${printZipCode(address.postalCode)}`;
    } 
    // Try and print something.
    else {
        return formatAddressAsString(address);
    }
}