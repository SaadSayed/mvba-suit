import { http, HttpResponse } from 'msw';
import { COPLAINTIFF_LIST } from '../constants/COPLAINTIFF_LIST';
import { ReactResponseListModel } from "../../../../TypeScript/CoPlaintiffsController.List.response";
import { CommonCoPlaintiffListItemModel } from '../../../../TypeScript/CommonCoPlaintiffListItemModel';
import { CoPlaintiffsAPI } from '../../../../app/api/referencePages/coPlaintiffs/constants';

type Params = {}
type Request = {}

export const getCoPlaintiffList = http.get<
    Params,
    Request,
    ReactResponseListModel<CommonCoPlaintiffListItemModel>
>(
    CoPlaintiffsAPI.List,
    () => {
        return HttpResponse.json(COPLAINTIFF_LIST);
    }
);
