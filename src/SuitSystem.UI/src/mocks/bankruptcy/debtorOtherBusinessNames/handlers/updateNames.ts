import { DebtorOtherBuisinessNameAPI } from '../../../../app/api/bankruptcy/debtorOtherBuisinessName/constants';
import { Request } from '../../../../TypeScript/BankruptcyDebtorOtherBusinessNamesReactController.Update.request';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyDebtorOtherBusinessNamesReactController.Update.response';
import { http, HttpResponse } from 'msw';
import { DebtorOtherBusinessNamesReactModel } from '../../../../TypeScript/DebtorOtherBusinessNamesReactModel';
import { Alert } from '../../../../TypeScript/Alert';
type Params = {
    id: string;
};

export const updateNames = http.put<
    Params,
    Request,
    ReactResponseModel<DebtorOtherBusinessNamesReactModel>
>(`${DebtorOtherBuisinessNameAPI.Get}:id`, async ({ params, request }) => {
    const { id } = params;
    const req = await request.json();

    return HttpResponse.json({
        Item: {
            BankruptcyCaseId: id,
            DBAs: req.DBAs ?? [],
            FDBAs: req.FDBAs ?? []
        },
        Alert: {
            Text: '',
            Type: 'success'
        } as Alert,
        AsyncNotifications: []
    });
});
