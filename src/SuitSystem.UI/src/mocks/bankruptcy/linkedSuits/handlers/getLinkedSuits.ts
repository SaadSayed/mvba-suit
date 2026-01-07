import { http, HttpResponse } from 'msw';
import { LIST } from '../constants/LIST';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyCaseReactController.ListLinkedSuits.response';
import { KeyAndDescriptionReactModel } from '../../../../TypeScript/KeyAndDescriptionReactModel';
import { LinkSuitsAPI } from '../../../../app/api/bankruptcy/linkSuits/constants';
type Params = {
    id: string;
};
type Request = {};
export const getLinkedSuits = http.get<
    Params,
    Request,
  ReactResponseListModel<KeyAndDescriptionReactModel>
    >(`${LinkSuitsAPI.List}:id`, async ({ params }) => {
        return HttpResponse.json(LIST);
    }
);
