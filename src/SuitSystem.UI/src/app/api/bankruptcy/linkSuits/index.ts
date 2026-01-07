import { removeSuitFromBankruptcy } from "./removeSuitFromBankruptcy";
import { searchSuitsForBankruptcy } from "./searchSuitsForBankruptcy";
import { addSuitsToBankruptcy } from "./addSuitToBankruptcy";
import { getSuitList } from "./getSuitList";

export default {
    search: searchSuitsForBankruptcy,
    remove: removeSuitFromBankruptcy,
    link: addSuitsToBankruptcy,
    list: getSuitList
}