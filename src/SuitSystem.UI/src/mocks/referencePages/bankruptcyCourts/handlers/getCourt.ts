import { http, HttpResponse } from 'msw';
import { LIST } from '../constants/LIST';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyCourtsController.Get.response';
import { BankruptcyCourtsAPI } from '../../../../app/api/referencePages/BankruptcyCourts/constants';
import { AlertType } from '../../../../app/interfaces/AlertType';
import { Alert } from '../../../../TypeScript/Alert';
import { BankruptcyCourtModel } from '../../../../TypeScript/BankruptcyCourtModel';
import { STATE_LIST } from '../../../../app/constants/STATE_LIST';
import { matchStringToListOption } from '../../../../app/utilities/listOption/matchStringToListOption';
import { IListOption } from '../../../../app/interfaces/IListOption';

type Params = {
    id: string;
};
type Request = {};
export const getCourt = http.get<
    Params,
    Request,
    ReactResponseModel<BankruptcyCourtModel>
    >(`${BankruptcyCourtsAPI.Get}:id`, async ({ params }) => {
        const { id } = params;
        const court = LIST.Items.find(
            (court) => court.Id === id
        );
        const res = court ?? LIST.Items[0];
        const state = matchStringToListOption(res.State, STATE_LIST) as IListOption
        const Item = {
            Id: res.Id,
            City: res.City,
            District: res.District ?? '',
            Division: res.Division ?? '',
            State: { Key: state?.value, Description: state?.label },
            Inactive: false,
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
