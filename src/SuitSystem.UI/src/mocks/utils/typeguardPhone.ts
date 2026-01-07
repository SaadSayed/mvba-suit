import { ReactPhoneModel } from '../../TypeScript/ReactPhoneModel';
import { RequestPhoneModel } from '../../TypeScript/RequestPhoneModel';
import { MOCK_ReactPhoneModel } from '../constants';

export function typeguardPhone(req: RequestPhoneModel | null): ReactPhoneModel {
    return req
        ? {
              Number: req.Number ?? '',
              Extension: req.Extension ?? ''
          }
        : MOCK_ReactPhoneModel;
}
