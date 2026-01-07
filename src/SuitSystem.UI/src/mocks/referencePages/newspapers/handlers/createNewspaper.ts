import { http, HttpResponse } from 'msw';
import { Request } from "../../../../TypeScript/NewspapersController.Create.request";
import {ReactResponseModel  } from "../../../../TypeScript/NewspapersController.Create.response";
import { NEWSPAPER_LIST } from '../constants/NEWSPAPER_LIST';
import { NewspaperModel } from '../../../../TypeScript/NewspaperModel';
import { AlertType } from '../../../../app/interfaces/AlertType';
import { Alert } from '../../../../TypeScript/Alert';
import { NewspapersAPI } from '../../../../app/api/referencePages/newspapers/constants';
import { typeguardAddress } from '../../../utils/typeguardAddress';
import { typeguardPhone } from '../../../utils/typeguardPhone';
import { findListOption } from '../../../../app/utilities/listOption/findListOption';
import { COUNTRY_LIST } from '../../../../app/constants/COUNTRY_LIST';

type AddCommentParams = {};

export const createNewspaper = http.post<
    AddCommentParams,
    Request,
    ReactResponseModel<NewspaperModel> 
>(
    NewspapersAPI.Create,
   async ({ request }) => {
        const req = await request.json();
        const f = findListOption(req.County, COUNTRY_LIST);
        const Item: NewspaperModel = {
            CanDownloadLabel: true,
             Address: typeguardAddress(req.Address),
            Comment: req.Comment ?? '',
            ContactName: req.ContactName ?? '',
            Email: req.Email ?? '',
            Fax: typeguardPhone(req.Fax),
            Id: `Test-${Math.random() * 1000}`,
            Name: req.Name,
            Phone: typeguardPhone(req.Phone),
            PublicationDay: req.PublicationDay ?? '',
            County: { Key: req.County, Description: f?.label ?? '' },
        }
        return HttpResponse.json({
            Item,
            Alert: {
                Text: 'Newspaper Created',
                Type: AlertType.Success
            } as Alert,
            AsyncNotifications: []
        });
    }
);
