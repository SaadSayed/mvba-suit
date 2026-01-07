import { createHold } from './createHold';
import { getHold } from './getHold';
import { updateHold } from './updateHold';
import { getHoldList } from './getHoldList';
import { setSortOrder } from './setSortOrder';
export default {
    create: createHold,
    get: getHold,
    getList: getHoldList,
    update: updateHold,
    setSortOrder,
};