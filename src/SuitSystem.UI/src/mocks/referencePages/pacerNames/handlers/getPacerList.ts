import { http, HttpResponse } from 'msw';
import { BankruptcyPacerNameCorrectionListItemModel } from '../../../../TypeScript/BankruptcyPacerNameCorrectionListItemModel';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyPacerNameCorrectionsController.List.response';
import { PacerAPI } from '../../../../app/api/referencePages/pacerNames/constants';
import { LIST } from '../constants/LIST';

type Params = {} 
type Request = {}

export const getPacerList = http.get<
    Params,
    Request,
    ReactResponseListModel<BankruptcyPacerNameCorrectionListItemModel>
>(
    PacerAPI.List,
    async () => {
        return HttpResponse.json(LIST);
    }
);
