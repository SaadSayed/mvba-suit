import Debug from 'debug';
import { ReactResponseListModel } from '../../../TypeScript/HoldsController.List.response';
import { getAPI } from '../configuration/axiosMethodCalls';
import { IHoldListItem } from '../../interfaces/IHold';
import { checkResponseListModel } from '../utils';
import { HoldListItem } from '../../../TypeScript/HoldListItem';
import { transform } from 'lodash';
import { transformHoldListItemToHold } from '../../utilities/holds/transformHoldListItemToHold';

const log = Debug('app:holds:getHoldsList');

export const getHoldList = async (): Promise<IHoldListItem[]> => {
    try {
        const response = await getAPI(`/Holds/List`);
        const dataResponse: ReactResponseListModel<HoldListItem> = response.data
        const Items = dataResponse.Items;
        checkResponseListModel(dataResponse);
        return Items.map(transformHoldListItemToHold);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
