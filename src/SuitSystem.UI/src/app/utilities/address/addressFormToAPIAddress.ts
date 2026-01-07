import { IAddressFormData } from '../../../components/Form/Address/interface';
import { ReactUsAddressModel } from '../../../TypeScript/ReactUsAddressModel';
import { RequestUsAddressModel } from '../../../TypeScript/RequestUsAddressModel';
import { NORTH_AMERICAN_STATE_LIST } from '../../constants/NORTH_AMERICA_STATE_LIST';
import { findListOption } from '../listOption/findListOption';

interface AddressFormData {
    Address: ReactUsAddressModel;
}

interface Request {
    Address: RequestUsAddressModel;
}

/**
 * Use rest spread to convert a form address form to an API address
 * @param address 
 * @returns 
 */
export function addressFormToAPIAddress<T extends IAddressFormData>(
    address: T
): AddressFormData {
    const state = findListOption(address.State, NORTH_AMERICAN_STATE_LIST)
    return {
        Address: {
            CareOf: address.CareOf,
            City: address.City,
            State: {
                Key: state?.value ?? '',
                Description: state?.label ?? ''
            },  
            Street: address.Street,
            ZipCode: address.ZipCode,
            ZipPlus: address.ZipPlus
        }
    };
}

export function addressFormToAPIRequest<T extends IAddressFormData>(
    address: T
): Request {
    return {
        Address: {
            CareOf: address.CareOf,
            City: address.City,
            StateKey: address.State,
            Street: address.Street,
            ZipCode: address.ZipCode,
            ZipPlus: address.ZipPlus
        }
    };
}