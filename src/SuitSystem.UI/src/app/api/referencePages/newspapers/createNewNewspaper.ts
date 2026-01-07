import Debug from 'debug';
import { NewspaperModel } from '../../../../TypeScript/NewspaperModel';
import { Request } from '../../../../TypeScript/NewspapersController.Create.request';
import { ReactResponseModel } from '../../../../TypeScript/NewspapersController.Create.response';
import { INewspaper } from '../../../../pages/reference/Newspapers/INewspaper';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { transformNewspaperModelToNewspaper } from './utils';
import { checkResponseModel } from '../../utils';
import { NewspapersAPI } from './constants';
import { convertNewsPaperFormToRequestAPIModel } from '../../../stores/newspaperStore/utils';
import { INewspaperFormData } from '../../../../pages/reference/Newspapers/Edit/validation';

const log = Debug('api:newspaper:createNewNewspaper');

/**
 * New Newspaper
 */
export const createNewNewspaper = async (
    data: INewspaperFormData
): Promise<INewspaper> => {
    const request: Request = {
        ...convertNewsPaperFormToRequestAPIModel(data),
    }
    log('data: ', data);
    try {
        const response = await postAPI(NewspapersAPI.Create, request);
        const responseData: ReactResponseModel<NewspaperModel> = response.data;
        checkResponseModel(responseData);
        return transformNewspaperModelToNewspaper(responseData.Item);
      
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
