import { getSubjurisdictionsForJurisdiction } from "./getSubjurisdictionsForJurisdiction";
import { getHoldsList } from "./getHoldsList";
import { getPropertyTypeList } from "./getPropertyTypeList";
import { getDataloadsForJurisdiction } from "./getDataloadsForJurisdiction";
import { getScheduleDisplayTypes } from "./getScheduleDisplayTypes";
import { getAttorneyList } from "./getAttorneyList";

export default [
    getHoldsList,
    getPropertyTypeList,
    getSubjurisdictionsForJurisdiction,
    getDataloadsForJurisdiction,
    getScheduleDisplayTypes,
    getAttorneyList
]