import { http, HttpResponse } from 'msw';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyAttorneysReactController.Get.response';
import { BankruptcyAttorneyAPI } from '../../../../app/api/bankruptcy/attorney/constants';
import { LIST } from '../constants/LIST';
import { BankruptcyAttorneyReactModel } from '../../../../TypeScript/BankruptcyAttorneyReactModel';
import { Alert } from '../../../../TypeScript/Alert';

type Params = {
    id: string;
};
type Request = {};
export const getAttorney = http.get<
    Params,
    Request,
    ReactResponseModel<BankruptcyAttorneyReactModel>
    >(`${BankruptcyAttorneyAPI.Get}:id`, async ({ params }) => {
        const item = LIST.Items.find(
            (attorney) => attorney.Id === params.id
        );
        return HttpResponse.json({
            Item: item ?? LIST.Items[0],
                "Alert": {
                    "Text": "",
                    "Type": "success"
                } as Alert,
                "AsyncNotifications": []
        });
    }
);
