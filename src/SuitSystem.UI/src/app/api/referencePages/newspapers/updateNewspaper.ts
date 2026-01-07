import Debug from 'debug';
import { NewspaperModel } from '../../../../TypeScript/NewspaperModel';
import { Request } from '../../../../TypeScript/NewspapersController.Update.request';
import { ReactResponseModel } from '../../../../TypeScript/NewspapersController.Update.response';
import { INewspaper } from '../../../../pages/reference/Newspapers/INewspaper';
import { putAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseModel } from '../../utils';
import { transformNewspaperModelToNewspaper } from './utils';
import { NewspapersAPI } from './constants';
import { INewspaperFormData } from '../../../../pages/reference/Newspapers/Edit/validation';
import { convertNewsPaperFormToRequestAPIModel } from '../../../stores/newspaperStore/utils';
const log = Debug('api:newspaper:updateNewspaper');

export const updateNewspaper = async (data: INewspaperFormData, id: string): Promise<INewspaper> => {
    const request: Request = {
        ...convertNewsPaperFormToRequestAPIModel(data),
        Id: id
    }
    log('data: ', data);
    try {
        const response = await putAPI(NewspapersAPI.Update, request);
        const responseData =
            response.data as ReactResponseModel<NewspaperModel>;
        checkResponseModel(responseData);
        return transformNewspaperModelToNewspaper(responseData.Item);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
