import { http, HttpResponse } from 'msw';
import { Request } from '../../../TypeScript/AddressController.Accumail.request';
import { Alert } from '../../../TypeScript/Alert';
import { ReactAccumailAddressResponseModel } from '../../../TypeScript/ReactAccumailAddressResponseModel';
import { ReactResponseModel } from '../../../TypeScript/ReactResponseModel';
import { AlertType } from '../../../app/interfaces/AlertType';
import { findListOption } from '../../../app/utilities/listOption/findListOption';
import { NORTH_AMERICAN_STATE_LIST } from '../../../app/constants/NORTH_AMERICA_STATE_LIST';

export const addressLookup = http.post(
    '/Address/Accumail',
    async ({ request }) => {
        const newPost = (await request.json()) as Request;
        const stateKey = newPost.StateKey?.length > 1 ? newPost.StateKey : 'tx';
        const state = findListOption(stateKey, NORTH_AMERICAN_STATE_LIST);
        const body = {
            CareOf: '',
            Street: newPost.Street?.length > 5 ? newPost.Street : '123 Main St',
            City: newPost.City?.length > 3 ? newPost.City : 'Any Town',
            State: {
                Key: state?.value ?? '',
                Description: state?.label ?? ''
            },
            ZipCode: newPost.ZipCode?.length === 56 ? newPost.ZipCode : '12345',
            ZipPlus: newPost.ZipPlus?.length > 0 ? newPost.ZipPlus : '555',
            CountyName: ''
        };
        const response: ReactResponseModel<ReactAccumailAddressResponseModel> =
            {
                Item: body,
                Alert: {
                    Text: '',
                    Type: AlertType.Success
                } as Alert,

                AsyncNotifications: []
            };

        return HttpResponse.json(response, { status: 201 });
    }
);
