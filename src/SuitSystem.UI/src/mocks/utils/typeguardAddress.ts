import { NORTH_AMERICAN_STATE_LIST } from '../../app/constants/NORTH_AMERICA_STATE_LIST';
import { findListOption } from '../../app/utilities/listOption/findListOption';
import { ReactUsAddressModel } from '../../TypeScript/ReactUsAddressModel';
import { RequestUsAddressModel } from '../../TypeScript/RequestUsAddressModel';
import { MOCK_ReactUsAddressModel } from '../constants';

export function typeguardAddress(
    req: RequestUsAddressModel | null
): ReactUsAddressModel {

    const stateKey = req?.StateKey ?? 'tx';
    const state = findListOption(stateKey, NORTH_AMERICAN_STATE_LIST);
    return req
        ? {
              CareOf: req.CareOf ?? '',
              City: req.City ?? '',
              Street: req.Street ?? '',
              State: {
                    Key: state?.value ?? '',
                    Description: state?.label ?? ''
              },
              ZipCode: req.ZipCode ?? '',
              ZipPlus: req.ZipPlus ?? ''
          }
        : MOCK_ReactUsAddressModel;
}

