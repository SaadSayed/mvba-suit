import { http, HttpResponse } from 'msw';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyParticipantsReactController.List.response';
import { BankruptcyParticipantAPI } from '../../../../app/api/bankruptcy/participant/constants';
import { BankruptcyParticipantReactModel } from '../../../../TypeScript/BankruptcyParticipantReactModel';
import { LIST } from '../constants/LIST';

type Params = {
    id: string;
};
type Request = {};
export const getParticipantList = http.get<
    Params,
    Request,
    ReactResponseListModel<BankruptcyParticipantReactModel>
    >(`${BankruptcyParticipantAPI.List}:id`, async ({ params }) => {
        return HttpResponse.json(LIST);
    }
);
