import { update } from "lodash";
import { createCourt } from "./createCourt";
import { getCourt } from "./getCourt";
import { getCourtList } from "./getCourtList";
import { updateCourt } from "./updateCourt";
import { deleteCourts } from "./deleteCourts";

export default {
    get: getCourt,
    list: getCourtList,
    create: createCourt,
    update: updateCourt,
    delete: deleteCourts
}