import { http, HttpResponse } from 'msw';
import { TRACT_LIST } from '../constants/TRACT_LIST';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyTractsReactController.Get.response';
import { AlertType } from '../../../../app/interfaces/AlertType';
import { Alert } from '../../../../TypeScript/Alert';
import { BankruptcyTractReactModel } from '../../../../TypeScript/BankruptcyTractReactModel';
import { BankruptcyTractAPI } from '../../../../app/api/bankruptcy/tract/constants';

type Params = {
    id: string;
};
type Request = {};
export const getTract = http.get<
    Params,
    Request,
    ReactResponseModel<BankruptcyTractReactModel>
    >(`${BankruptcyTractAPI.Get}:id`, async ({ params }) => {
        const { id } = params;
        const tract = TRACT_LIST.Items.find(
            (tract) => tract.Id === id
        );
        const res = tract ?? TRACT_LIST.Items[0];
      
        return HttpResponse.json({
            Item: res,
            Alert: {
                Text: '',
                Type: AlertType.Success
            } as Alert,
            AsyncNotifications: []
        });
    }
);
