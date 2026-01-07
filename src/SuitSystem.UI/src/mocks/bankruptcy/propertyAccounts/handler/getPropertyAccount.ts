import { http, HttpResponse } from 'msw';
import { LIST } from '../constants/LIST';
import { BankruptcyPropertyAccountReactModel } from '../../../../TypeScript/BankruptcyPropertyAccountReactModel';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.Get.response';
import { BankruptcyPropertyAccountAPI } from '../../../../app/api/bankruptcy/propertyAccounts/constants';
import { Alert } from '../../../../TypeScript/Alert';

type Params = {
    id: string;
};
type Request = {};
export const getPropertyAccount = http.get<
    Params,
    Request,
    ReactResponseModel<BankruptcyPropertyAccountReactModel>
>(`${BankruptcyPropertyAccountAPI.Get}:id`, async ({ params }) => {
    return HttpResponse.json({
        Alert: {
            Text: '',
            Type: 'success'
        } as Alert,
        AsyncNotifications: [],
        Item: LIST.Items[0]
    });
});
