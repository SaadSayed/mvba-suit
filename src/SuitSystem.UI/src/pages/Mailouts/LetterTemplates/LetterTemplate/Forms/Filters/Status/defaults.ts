import { OptionIncludeExcludeOnly } from "../../../../../../../app/interfaces/options";
import { IBankruptcyAndSuitStatusFormData } from "./interfaces";

export const STATUS_DEFAULTS: IBankruptcyAndSuitStatusFormData = {
    IncludeBankruptcyAccounts: [],
    ActiveSuits: OptionIncludeExcludeOnly.Include,
    Judgments: OptionIncludeExcludeOnly.Include
}