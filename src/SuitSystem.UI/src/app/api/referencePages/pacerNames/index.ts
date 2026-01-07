import { createPacer } from "./createPacer";
import { deletePacer } from "./deletePacer";
import { getPacer } from "./getPacer";
import { getPacerList } from "./getPacerList";
import { updatePacer } from "./updatePacer";

export default {
    get: getPacer,
    list: getPacerList,
    create: createPacer,
    update: updatePacer,
    delete: deletePacer
}