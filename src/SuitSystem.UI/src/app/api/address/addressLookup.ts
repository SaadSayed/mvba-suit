import Debug from 'debug';

import { Request } from '../../../TypeScript/AddressController.Accumail.request';
import { ReactAccumailAddressResponseModel } from '../../../TypeScript/ReactAccumailAddressResponseModel';
import { ReactResponseModel } from '../../../TypeScript/AddressController.Accumail.response';
import { loadPostAPICall } from '../configuration/axiosMethodCalls';
import { IAddress } from '../../interfaces/IAddress';
import { APIToAddress } from '../../utilities/address/conversionUtils';

const log = Debug('api:address:addressLookup');

export const addressLookup = async (data: Request): Promise<IAddress> => {
    log('data');
    try {
        const response = await loadPostAPICall(
            `Address/Accumail`,
            data
        );
        // Just adding this type here incase the API changes.
        const dataResponse = response.data as ReactResponseModel<ReactAccumailAddressResponseModel>;
        const address = dataResponse.Item as ReactAccumailAddressResponseModel
        return APIToAddress(address);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
