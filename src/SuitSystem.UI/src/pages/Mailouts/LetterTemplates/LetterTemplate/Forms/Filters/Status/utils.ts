import { LetterTemplateModel } from "../../../../../../../TypeScript/LetterTemplateModel";
import { APIKeyAndDescriptionToListOption } from "../../../../../../../app/utilities/listOption/APIKeyAndDescriptionToListOption";
import { APIToOptionIncludeExcludeOnly } from "../../../../../../../app/utilities/options";
import { IBankruptcyAndSuitStatus } from "./interfaces";

export function APIToBankruptcyAndSuitStatus(api: LetterTemplateModel): IBankruptcyAndSuitStatus {
    return {
        includeBankruptcyAccounts: api.IncludeBankruptcyAccounts ? ['includeBankruptcyAccounts'] : [],
        activeSuits: APIKeyAndDescriptionToListOption(api.ActiveSuits),
        judgments: APIKeyAndDescriptionToListOption(api.Judgments),
    }
}