import Debug from 'debug';
import { NewspaperModel } from '../../../../TypeScript/NewspaperModel';
import { ReactResponseModel } from '../../../../TypeScript/NewspapersController.Get.response';
import { INewspaper } from '../../../../pages/reference/Newspapers/INewspaper';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseModel } from '../../utils';
import { transformNewspaperModelToNewspaper } from './utils';
import { NewspapersAPI } from './constants';
const log = Debug('api:newspaper:getNewspaper');

export const getNewspaper = async (id: string): Promise<INewspaper> => {
    try {
        const response = await getAPI(`${NewspapersAPI.Get}${id}`);
        const dataResponse =
            response.data as ReactResponseModel<NewspaperModel>;
        checkResponseModel(dataResponse);
        return transformNewspaperModelToNewspaper(dataResponse.Item);
      
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
