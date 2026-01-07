import { http, HttpResponse } from 'msw';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyCourtsController.Create.response';
import { Request } from '../../../../TypeScript/BankruptcyCourtsController.Create.request';
import { BankruptcyCourtsAPI } from '../../../../app/api/referencePages/BankruptcyCourts/constants';
import { AlertType } from '../../../../app/interfaces/AlertType';
import { Alert } from '../../../../TypeScript/Alert';
import { BankruptcyCourtModel } from '../../../../TypeScript/BankruptcyCourtModel';
import { matchStringToListOption } from '../../../../app/utilities/listOption/matchStringToListOption';
import { STATE_LIST } from '../../../../app/constants/STATE_LIST';
import { IListOption } from '../../../../app/interfaces/IListOption';

type Params = {};

export const createCourt = http.post<
    Params,
    Request,
    ReactResponseModel<BankruptcyCourtModel>
    >(BankruptcyCourtsAPI.Update, async ({ params, request }) => {
        const req = await request.json();
    const state = matchStringToListOption(
        req.StateKey,
        STATE_LIST
    ) as IListOption;
        const Item = {
            Id: `Test-${Math.random() * 1000}`,
            City: req.City,
            District: req.District ?? '',
            Division: req.Division ?? '',
            State: { Key: state.value, Description: state.label },
            Inactive: true     
        }
        return HttpResponse.json({
            Item,
            Alert: {
                Text: '',
                Type: AlertType.Success
            } as Alert,
            AsyncNotifications: []
        });
    }
);
