import Debug from 'debug';
import { NewspaperModel } from '../../../../TypeScript/NewspaperModel';
import { ReactResponseListModel } from '../../../../TypeScript/NewspapersController.List.response';
import { INewspaper } from '../../../../pages/reference/Newspapers/INewspaper';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseListModel } from '../../utils';
import { transformNewspaperModelArraytoNewspaperArray } from './utils';
import { NewspapersAPI } from './constants';
const log = Debug('app:newspapers:getNewspaperList');

export const getNewspaperList = async (): Promise<INewspaper[]> => {
    try {
        const response = await getAPI(NewspapersAPI.List);
        const dataResponse =
            response.data as ReactResponseListModel<NewspaperModel>;
        checkResponseListModel(dataResponse);
        return transformNewspaperModelArraytoNewspaperArray(dataResponse.Items);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
