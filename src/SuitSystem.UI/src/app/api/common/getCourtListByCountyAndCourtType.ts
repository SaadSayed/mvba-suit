import Debug from 'debug';
import { ListModel } from '../../../TypeScript/ListsController.GetCourtsForCounty.response';
import { Request } from '../../../TypeScript/ListsController.GetCourtsForCounty.request';
import { convertKeyValueToListOption, convertListItemToListOption } from '../../../components/Form/utils';
import { IListOption } from '../../interfaces/IListOption';
import { loadPostAPICall } from '../configuration/axiosMethodCalls';
import { WorkingSets } from '../configuration/urls';

const log = Debug('components:dataLayer:methods:getCourtListByCounty');

/**
 * Fetch New Courts List for a given County and Court Type
 * @param data CourtsForCountyByKeyModel
 * @returns CourtsForCountyResultModel
 */
export const getCourtListByCountyAndCourtType = async (
    data: Request
): Promise<IListOption[]> => {
    log('data: ', data);
    try {
        const response = await loadPostAPICall(
            WorkingSets.GetCourtListByCounty,
            data
        );
        /**
         * TODO: Fix these interfaces do not match.
         * The interface DropDownList Model uses KeyValue but the Edit Litigation response
         * uses SemanticDropDown.
         */
        const responseData: ListModel = response.data;
        log("responseData", responseData)
        const list = convertListItemToListOption(responseData.Values);
        return list ?? [];

    // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
