import { http, HttpResponse } from 'msw';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyParticipantsReactController.Get.response';
import { BankruptcyParticipantAPI } from '../../../../app/api/bankruptcy/participant/constants';
import { BankruptcyParticipantReactModel } from '../../../../TypeScript/BankruptcyParticipantReactModel';
import { LIST } from '../constants/LIST';
import { Alert } from '../../../../TypeScript/Alert';

type Params = {
    id: string;
};
type Request = {};
export const getParticipant = http.get<
    Params,
    Request,
    ReactResponseModel<BankruptcyParticipantReactModel>
>(`${BankruptcyParticipantAPI.Get}:id`, async ({ params }) => {
    const { id } = params;
    const item = LIST.Items.find((item) => item.Id === id);
    const participant = {
        Item: item ?? LIST.Items[0],
        Alert: {
            Text: '',
            Type: 'success'
        } as Alert,
        AsyncNotifications: []
    };
    return HttpResponse.json(participant);
});
